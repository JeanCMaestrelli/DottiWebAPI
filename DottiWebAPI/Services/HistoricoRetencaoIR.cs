using System.Text.Json;
using System.Text.Json.Serialization;
using System.Globalization;
using DottiWebAPI.DTOs;

namespace DottiWebAPI.Services;

public sealed class FaixaRetencaoIR
{
    public int Codprovisao { get; set; }
    public decimal Valor { get; set; }
    public decimal Percentual { get; set; }
    public DateTime Data { get; set; }
}

/// <summary>Aplica ao mapa fechado as faixas registradas em seu fechamento.</summary>
public static class HistoricoRetencaoIR
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public static decimal BuscarPercentual(decimal valor, Mapa1DTO? mapa)
    {
        return BuscarFaixas(valor, mapa).Sum(faixa => faixa.Percentual);
    }

    public static List<FaixaRetencaoIR> BuscarFaixas(decimal valor, Mapa1DTO? mapa)
    {
        if (mapa?.FECHADO == true && mapa.IR_FAIXAS_ESTIMADAS == true)
        {
            // Mapas antigos receberam a configuração atual por aproximação. A vigência
            // da competência impede aplicar a regra de 2026 aos mapas de 2025.
            if (mapa.DTFINAL == null)
                throw new InvalidOperationException("O período do mapa é necessário para verificar a vigência do IR estimado.");

            var fim = DateTime.ParseExact(mapa.DTFINAL, "dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR"));

            return BuscarFaixas(valor, mapa, fim < DateTime.Today ? fim : DateTime.Today);
        }

        // No fechamento, o retrato contém apenas faixas já vigentes naquele dia.
        // Para mapas abertos, usa-se o cadastro vigente hoje.
        return BuscarFaixas(valor, mapa, mapa?.FECHADO == true ? DateTime.MaxValue : DateTime.Today);
    }

    public static decimal BuscarPercentual(decimal valor, Mapa1DTO? mapa, DateTime dataReferencia)
    {
        return BuscarFaixas(valor, mapa, dataReferencia).Sum(faixa => faixa.Percentual);
    }

    public static List<FaixaRetencaoIR> BuscarFaixas(decimal valor, Mapa1DTO? mapa, DateTime dataReferencia)
    {
        List<FaixaRetencaoIR> faixas;
        if (mapa?.FECHADO != true)
        {
            var registros = Helper.DLookup<ProvisoesDTO>(
                "SELECT CODPROVISAO, VALOR, PERCENTUAL, CONVERT(varchar(10), DATA, 23) AS DATA " +
                $"FROM CPROVISOESVALORES WHERE VALOR <= {valor.ToString(CultureInfo.InvariantCulture)}");

            faixas = registros.Select(registro => new FaixaRetencaoIR
            {
                Codprovisao = Convert.ToInt32(registro.CODPROVISAO, CultureInfo.InvariantCulture),
                Valor = Convert.ToDecimal(registro.VALOR, CultureInfo.InvariantCulture),
                Percentual = Convert.ToDecimal(registro.PERCENTUAL, CultureInfo.InvariantCulture),
                Data = DateTime.ParseExact(registro.DATA!, "yyyy-MM-dd", CultureInfo.InvariantCulture)
            }).ToList();
        }
        else
        {
            if (mapa.IR_FAIXAS == null)
                throw new InvalidOperationException("Mapa fechado sem registro das faixas de IR. Execute a migração do histórico de IR.");

            faixas = JsonSerializer.Deserialize<List<FaixaRetencaoIR>>(mapa.IR_FAIXAS, JsonOptions)
                ?? throw new InvalidOperationException("As faixas de IR do mapa são inválidas.");
        }

        if (faixas.Any(faixa => faixa.Data == default))
            throw new InvalidOperationException("Uma faixa de IR do mapa não possui data de vigência válida.");

        // A alteração de um mesmo limite substitui sua alíquota anterior a partir da vigência.
        return faixas.Where(faixa => faixa.Valor <= valor && faixa.Data.Date <= dataReferencia.Date)
            .GroupBy(faixa => faixa.Valor)
            .Select(grupo => grupo.OrderByDescending(faixa => faixa.Data)
                .ThenByDescending(faixa => faixa.Codprovisao).First())
            .OrderBy(faixa => faixa.Valor).ToList();
    }
}
