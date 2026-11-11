using System.Drawing;
using System.Globalization;
using FastReport;
using FastReport.Export.PdfSimple;
using FastReport.Table;
using FastReport.Utils;

namespace DottiWebAPI.Services;

public record DistribuicaoMensal(DateTime Mes, decimal Bruto, decimal IR, decimal Adiantamentos,
    IReadOnlyList<decimal>? AliquotasIR = null, IReadOnlyList<decimal>? AliquotasConfiguradas = null)
{
    public decimal Liquido => Bruto - IR - Adiantamentos;
}

/// <summary>Preenche o modelo aprovado com o resumo mensal, sem gravar sobre o arquivo FRX.</summary>
public static class RelatorioMensalPdf
{
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly Color CorCabecalho = Color.FromArgb(2, 70, 56);
    private static readonly Color CorTabela = Color.FromArgb(133, 113, 77);

    public static byte[] Gerar(string modelo, string socio, DateTime inicio, DateTime fim,
        IReadOnlyCollection<DistribuicaoMensal> valores)
    {
        using var report = new Report();
        report.Load(modelo);
        var page = (ReportPage)report.Pages[0];
        // Mantém cabeçalho, logotipo, cores, margens e rodapé do modelo existente.
        foreach (var band in page.Bands.Cast<BandBase>().ToList())
            band.Dispose();

        report.SetParameterValue("Socio", socio);
        report.SetParameterValue("Periodo", $"{inicio:dd/MM/yyyy} a {fim:dd/MM/yyyy}");

        var meses = new List<DistribuicaoMensal>();
        for (var mes = new DateTime(inicio.Year, inicio.Month, 1);
             mes <= new DateTime(fim.Year, fim.Month, 1); mes = mes.AddMonths(1))
        {
            var registros = valores.Where(x => x.Mes.Year == mes.Year && x.Mes.Month == mes.Month).ToList();
            meses.Add(new DistribuicaoMensal(mes, registros.Sum(x => x.Bruto),
                registros.Sum(x => x.IR), registros.Sum(x => x.Adiantamentos),
                registros.SelectMany(x => x.AliquotasIR ?? Array.Empty<decimal>()).Distinct().OrderBy(x => x).ToArray(),
                registros.SelectMany(x => x.AliquotasConfiguradas ?? Array.Empty<decimal>()).Distinct().OrderBy(x => x).ToArray()));
        }

        // Até 12 meses por tabela, mantendo a leitura em intervalos que atravessam anos.
        var blocos = meses.Chunk(12).ToArray();
        var temAdiantamentos = meses.Any(x => x.Adiantamentos != 0);
        for (var i = 0; i < blocos.Length; i++)
            AdicionarTabela(page, blocos[i], temAdiantamentos, i);

        if (meses.Any(UsaAliquotaComoReferencia))
        {
            var band = new DataBand { Name = "NotaAliquota", Parent = page, RowCount = 1, Height = 25 };
            _ = new TextObject
            {
                Name = "TextoNotaAliquota", Parent = band,
                Width = (page.PaperWidth - page.LeftMargin - page.RightMargin) * Units.Millimeters,
                Height = 25, Font = new Font("Arial", 8),
                Text = "A alíquota indicada é uma referência; a retenção depende de atingir o limite cadastrado."
            };
        }

        if (blocos.Length > 1)
        {
            var band = new DataBand { Name = "TotaisPeriodo", Parent = page, RowCount = 1, Height = 46 };
            _ = new TextObject
            {
                Name = "ResumoPeriodo", Parent = band, Width = (page.PaperWidth - page.LeftMargin - page.RightMargin) * Units.Millimeters,
                Height = 46, Font = new Font("Arial", 9, FontStyle.Bold),
                Text = $"Total do período:  Bruto {Moeda(meses.Sum(x => x.Bruto))}    " +
                       $"IR {Moeda(meses.Sum(x => x.IR))}    " +
                       (temAdiantamentos ? $"Adiantamentos {Moeda(meses.Sum(x => x.Adiantamentos))}    " : "") +
                       $"Líquido {Moeda(meses.Sum(x => x.Liquido))}"
            };
        }

        report.Prepare();
        using var stream = new MemoryStream();
        using var export = new PDFSimpleExport();
        report.Export(export, stream);
        return stream.ToArray();
    }

    private static string Moeda(decimal valor) => valor.ToString("C2", Cultura);
    private static string Percentual(decimal valor) => valor.ToString("0.##", Cultura) + "%";
    private static bool UsaAliquotaComoReferencia(DistribuicaoMensal mes) =>
        !(mes.AliquotasIR?.Any(x => x != 0) ?? false) &&
        (mes.AliquotasConfiguradas?.Any(x => x != 0) ?? false);
    private static IEnumerable<decimal> AliquotasParaExibir(DistribuicaoMensal mes) =>
        UsaAliquotaComoReferencia(mes) ? mes.AliquotasConfiguradas! : mes.AliquotasIR ?? Array.Empty<decimal>();

    private static void AdicionarTabela(ReportPage page, DistribuicaoMensal[] meses,
        bool temAdiantamentos, int indice)
    {
        var linhas = temAdiantamentos ? 5 : 4;
        var aliquotas = meses.SelectMany(AliquotasParaExibir)
            .Where(x => x != 0).Distinct().OrderBy(x => x).ToArray();
        var aliquotasVariaveis = aliquotas.Length > 1;
        const float espacoCabecalho = 18.9f; // 5 mm, como nos cabeçalhos dos demais modelos.
        var largura = (page.PaperWidth - page.LeftMargin - page.RightMargin) * Units.Millimeters;
        var band = new DataBand
        {
            Name = $"Mensal{indice}", Parent = page, RowCount = 1,
            Height = espacoCabecalho + linhas * 32 + (aliquotasVariaveis ? 12 : 0) + 18, KeepTogether = true
        };
        var table = new TableObject
        {
            Name = $"TabelaMensal{indice}", Parent = band,
            Top = espacoCabecalho,
            ColumnCount = meses.Length + 2, RowCount = linhas
        };
        table.Columns[0].Width = 205;
        const float larguraTotal = 90;
        var larguraValor = (largura - 205 - larguraTotal) / meses.Length;
        for (var c = 1; c < table.ColumnCount - 1; c++) table.Columns[c].Width = larguraValor;
        table.Columns[table.ColumnCount - 1].Width = larguraTotal;
        for (var c = 0; c < table.ColumnCount; c++)
            table.Columns[c].Name = $"Mensal{indice}Coluna{c}";
        for (var r = 0; r < linhas; r++)
        {
            table.Rows[r].Name = $"Mensal{indice}Linha{r}";
            table.Rows[r].Height = r == 2 && aliquotasVariaveis ? 44 : 32;
            for (var c = 0; c < table.ColumnCount; c++)
            {
                var cell = table[c, r];
                cell.Name = $"Mensal{indice}Celula{c}_{r}";
                cell.AllowExpressions = false;
                cell.Border.Lines = BorderLines.All;
                cell.Border.Color = CorTabela;
                cell.Font = new Font("Arial", meses.Length > 9 ? 7 : 9,
                    r == 0 || c == table.ColumnCount - 1 ? FontStyle.Bold : FontStyle.Regular);
                cell.HorzAlign = c == 0 ? HorzAlign.Left : HorzAlign.Right;
                cell.VertAlign = VertAlign.Center;
                if (r == 0)
                {
                    cell.Border.Color = Color.White;
                    cell.FillColor = CorCabecalho;
                    cell.TextColor = Color.White;
                    cell.HorzAlign = c == 0 ? HorzAlign.Left : HorzAlign.Center;
                }
                else if (c == 0)
                {
                    cell.Font = new Font("Arial", 8, FontStyle.Bold);
                    cell.Border.Color = Color.White;
                    cell.FillColor = CorTabela;
                    cell.TextColor = Color.White;
                }
            }
        }
        table[0, 1].Text = "Valor bruto distribuição de lucros";
        table[0, 2].Text = aliquotas.Length == 1 ? $"Retenção IR ({Percentual(aliquotas[0])})"
            : aliquotasVariaveis ? "Retenção IR (por mês)" : "Retenção IR";
        if (temAdiantamentos) table[0, 3].Text = "Adiantamentos";
        table[0, linhas - 1].Text = "Valor líquido a receber";
        for (var c = 0; c < meses.Length; c++)
        {
            var mes = meses[c];
            table[c + 1, 0].Text = Cultura.TextInfo.ToTitleCase(mes.Mes.ToString("MMMM", Cultura)) + $"\n{mes.Mes:yyyy}";
            PreencherValores(table, c + 1, mes, temAdiantamentos);
            if (aliquotasVariaveis && AliquotasParaExibir(mes).Any(x => x != 0))
            {
                var taxasMes = AliquotasParaExibir(mes).Where(x => x != 0).Distinct().OrderBy(x => x);
                table[c + 1, 2].Text += "\n(" + string.Join(" / ", taxasMes.Select(Percentual)) + ")";
                table[c + 1, 2].Font = new Font("Arial", meses.Length > 9 ? 6 : 8);
            }
        }
        table[table.ColumnCount - 1, 0].Text = "Total";
        PreencherValores(table, table.ColumnCount - 1,
            new DistribuicaoMensal(default, meses.Sum(x => x.Bruto), meses.Sum(x => x.IR),
                meses.Sum(x => x.Adiantamentos)), temAdiantamentos);
    }

    private static void PreencherValores(TableObject table, int coluna, DistribuicaoMensal valor,
        bool temAdiantamentos)
    {
        table[coluna, 1].Text = Moeda(valor.Bruto);
        table[coluna, 2].Text = Moeda(valor.IR);
        if (temAdiantamentos) table[coluna, 3].Text = Moeda(valor.Adiantamentos);
        table[coluna, table.RowCount - 1].Text = Moeda(valor.Liquido);
    }
}
