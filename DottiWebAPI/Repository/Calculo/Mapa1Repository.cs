
using Dapper;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Services;
using FastReport.Data;
using FastReport.Utils;
using Microsoft.Data.SqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Crmf;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Intrinsics.X86;
using System.Security.Policy;

namespace DottiWebAPI.Repository.Login
{
    public class Mapa1Repository : Mapa1Interface
    {
        private readonly DapperContext _context;
        private readonly ContasReceberInterface _IContasReceber;
        private readonly RendimentosInterface _IReceitasFinanceiras;
        private readonly ContasPagarInterface _IContasPagar;
        private readonly OutrasReceitasInterface _IOutrasReceitas;
        int _CodNovoMapa;
        AuxCalculoMapaDTO auxCalculo = new AuxCalculoMapaDTO();

        public Mapa1Repository(DapperContext context, ContasReceberInterface ContasReceber, RendimentosInterface ReceitasFinanceiras,ContasPagarInterface contasPagar, OutrasReceitasInterface IOutrasReceita)
        {
            _context = context;
            _IContasReceber = ContasReceber;
            _IReceitasFinanceiras = ReceitasFinanceiras;
            _IContasPagar = contasPagar;
            _IOutrasReceitas = IOutrasReceita;
        }



        public ResponseDtoWithData<RelatorioMapa1AnualDTO> GetReceitaAnual(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = @"
                SELECT 
                    M.CODIGO,
                    M.DTINICIAL,
                    M.DTFINAL,
                    M.FECHADO,
                    M.ESCOLHIDO,
                    C.CODMAPA1,
                    C.CGERENCIAL,
                    C.CODNUCLEO,
                    C.NUCLEO,
                    C.VALOR,
                    C.PORCENT,
                    FORMAT(C.VALOR, 'N2', 'pt-BR') AS VALORFORMAT,
                    C.PORCENT,
                    FORMAT(C.PORCENT, 'N2', 'pt-BR') AS PORCENTF

                FROM 
                    [MAPA1] M
                INNER JOIN 
                    [MAPA1CCUSTO] C ON M.CODIGO = C.CODMAPA1
                WHERE 
                    M.FECHADO = 1 
                    AND M.ESCOLHIDO = 1
                    AND C.CGERENCIAL = '1.1'
                    AND M.DTINICIAL >= @DataInicial
                    AND M.DTFINAL <= @DataFinal
                ORDER BY 
                    M.DTINICIAL ASC,
                    M.DTFINAL ASC,
                CASE 
                    WHEN C.CODNUCLEO = 1 THEN 1
                    WHEN C.CODNUCLEO = 5 THEN 2
                    WHEN C.CODNUCLEO = 2 THEN 3
                    WHEN C.CODNUCLEO = 6 THEN 4
                    WHEN C.CODNUCLEO = 3 THEN 5
                    WHEN C.CODNUCLEO = 7 THEN 6
                    WHEN C.CODNUCLEO = 4 THEN 7
                    WHEN C.CODNUCLEO = 8 THEN 8
                    ELSE 9
                END";

                    var parametros = new
                    {
                        DataInicial = Convert.ToDateTime(datainicial),
                        DataFinal = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                    var rawData = connection.Query(query, parametros);

                    var resultado = rawData
                        .GroupBy(r => new
                        {
                            Codigo = (int)r.CODIGO,
                            DtInicial = Convert.ToString(r.DTINICIAL),
                            DtFinal = Convert.ToString(r.DTFINAL),
                            Fechado = (bool)r.FECHADO,
                            Escolhido = (bool)r.ESCOLHIDO
                        })
                        .Select(g =>
                        {
                            var centros = g.Select(c => new RelMapa1AnualCCDTO
                            {
                                CodMapa1 = c.CODMAPA1,
                                CGerencial = c.CGERENCIAL,
                                CodNucleo = c.CODNUCLEO,
                                Nucleo = c.NUCLEO,
                                Valor = (decimal)c.VALOR,
                                ValorFormat = c.VALORFORMAT,
                                Porcent = (decimal)c.PORCENT,
                                Porcentf = c.PORCENTF
                            }).ToList();

                            // Calcular totais
                            var totalValor = centros.Sum(x => x.Valor);
                            var totalPorcent = centros.Sum(x => x.Porcent);

                            // Adicionar linha de total
                            centros.Add(new RelMapa1AnualCCDTO
                            {
                                CodMapa1 = 0,
                                CGerencial = "TOTAL",
                                CodNucleo = 0,
                                Nucleo = "Total Geral",
                                Valor = totalValor,
                                ValorFormat = totalValor.ToString("N2", new CultureInfo("pt-BR")),
                                Porcent = totalPorcent,
                                Porcentf = "0,00"
                            });

                            return new RelMapa1AnualDTO
                            {
                                Codigo = g.Key.Codigo,
                                DtInicial = g.Key.DtInicial,
                                DtFinal = g.Key.DtFinal,
                                Fechado = g.Key.Fechado,
                                Escolhido = g.Key.Escolhido,
                                CentrosCusto = centros
                            };
                        })
                        .ToList();

                    connection.Close();
                    connection.Dispose();


                    var resumoPorNucleo = rawData
                    .GroupBy(c => new { CodNucleo = c.CODNUCLEO, Nucleo = c.NUCLEO })
                    .Select(g => new RelMapa1AnualCCDTO
                    {
                        CodMapa1 = 0,
                        CGerencial = "RESUMO",
                        CodNucleo = g.Key.CodNucleo,
                        Nucleo = g.Key.Nucleo,
                        Valor = g.Sum(x => (decimal)x.VALOR),
                        ValorFormat = g.Sum(x => (decimal)x.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        Porcent = g.Sum(x => (decimal)x.PORCENT),
                        Porcentf = g.Sum(x => (decimal)x.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(x =>
                                x.CodNucleo == 1 ? 1 :
                                x.CodNucleo == 5 ? 2 :
                                x.CodNucleo == 2 ? 3 :
                                x.CodNucleo == 6 ? 4 :
                                x.CodNucleo == 3 ? 5 :
                                x.CodNucleo == 7 ? 6 :
                                x.CodNucleo == 4 ? 7 :
                                x.CodNucleo == 8 ? 8 : 9
                            ).ToList();


                    var totalValor = resumoPorNucleo.Sum(x => x.Valor);

                    var centros = new RelMapa1AnualCCDTO
                    {
                        CodMapa1 = 0,
                        CGerencial = "TOTAL",
                        CodNucleo = 0,
                        Nucleo = "Total Geral",
                        Valor = (decimal)totalValor,
                        ValorFormat = totalValor.ToString("N2", new CultureInfo("pt-BR")),
                        Porcent = 0,
                        Porcentf = "0,00"
                    };

                    resumoPorNucleo.Add(centros);

                    var retorno = new List<RelatorioMapa1AnualDTO>();

                    retorno.Add(new RelatorioMapa1AnualDTO
                    {
                        Relatorio = resultado,
                        TotalCentosCusto = resumoPorNucleo
                    });

                    return new ResponseDtoWithData<RelatorioMapa1AnualDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = retorno
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RelatorioMapa1AnualDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}"
                    };
                }
            }
        }

        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO,FECHADO,ESCOLHIDO " +
                        $"from MAPA1 " +
                        $"where DTINICIAL >= @DTINICIAL and DTFINAL < @DTFINAL " +
                        "order by CODIGO";

                    var parametros = new
                    {
                        DTINICIAL = Convert.ToDateTime(datainicial),
                        DTFINAL = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                var result = connection.Query<Mapa1DTO>(query, parametros);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<Mapa1DTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<Mapa1DTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<Mapa1Participacoes> GetAllMapa1(int codigo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    //############## BUSCA MAPA1 ###########################################
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO, FECHADO, IR_FAIXAS, IR_FAIXAS_ESTIMADAS " +
                        $"from MAPA1 where CODIGO = '{codigo}';";

                    var mapa1 = connection.Query<Mapa1DTO>(query);
                    //############## BUSCA MAPA1 ###########################################

                    //############## BUSCA PARTICIPAÇÕES ###########################################
                    query = @$"select 
                            ROW_NUMBER() OVER (ORDER BY CGERENCIAL.CGERENCIAL) AS CODIGO,
                            MAPA1TOTAIS.CODMAPA1,
                            CGERENCIAL.CGERENCIAL,
                            CGERENCIAL.DESCRICAO,
                            CIMPOSTOS.CODIMPOSTO,
                            CIMPOSTOS.DESCRICAO AS IMPOSTO,
                            MAPA1TOTAIS.PARTIC,
                            FORMAT(MAPA1TOTAIS.PARTIC, 'N', 'pt-BR') AS PARTICF,
                            MAPA1TOTAIS.TOTAIS,
                            FORMAT(MAPA1TOTAIS.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                            from CGERENCIAL
                            LEFT JOIN MAPA1TOTAIS ON
                            CGERENCIAL.CGERENCIAL = MAPA1TOTAIS.CGERENCIAL 
                            LEFT JOIN CIMPOSTOS ON 
                            MAPA1TOTAIS.CODIMPOSTO = CIMPOSTOS.CODIMPOSTO 
                            WHERE MAPA1TOTAIS.CODMAPA1 = {codigo} 
                            order by CGERENCIAL.cgerencial";

                    var totais = connection.Query<Mapa1TotaisDTO>(query);

                    var listaOrdenada = totais.OrderBy(x => x.CGERENCIAL, Comparer<string>.Create(Helper.CompareHierarquiaCGerencial)).ToList();


                    //############## BUSCA PARTICIPAÇÕES ###########################################

                    //############## BUSCA CENTROS DE CUSTO ###########################################
                    query = $@"SELECT *, CODNUCLEO, 
                     FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                     FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                     FROM MAPA1CCUSTO 
                     WHERE CODMAPA1 = {codigo} 
                     ORDER BY CASE 
                        WHEN CODNUCLEO = 1 THEN 1 
                        WHEN CODNUCLEO = 5 THEN 2 
                        WHEN CODNUCLEO = 2 THEN 3 
                        WHEN CODNUCLEO = 6 THEN 4 
                        WHEN CODNUCLEO = 3 THEN 5 
                        WHEN CODNUCLEO = 7 THEN 6 
                        WHEN CODNUCLEO = 4 THEN 7 
                        WHEN CODNUCLEO = 8 THEN 8 
                        WHEN CODNUCLEO = 13 THEN 9 
                     END, cgerencial, nucleo;";

                    var totcentroscusto = connection.Query<Mapa1CentroCustoDTO>(query);
                    //############## BUSCA CENTROS DE CUSTO ###########################################

                    //############## BUSCA DISTRIBUIÇÃO FUNDO COMUM ###########################################
                    query = $@"select 
                    MAPA1DIST.CODIGO, 
                    MAPA1DIST.CODMAPA1,
                    MAPA1DIST.CODSOCIO,
                    CSOCIOS.ADIANTAMENTO,
                    CSOCIOS.NOME,
                    MAPA1DIST.CODGRUPO,
                    CGRUPOS.DESCRICAO AS GRUPO,
                    MAPA1DIST.PORCENTAGEM,
                    FORMAT(MAPA1DIST.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                    MAPA1DIST.TOTAIS,
                    FORMAT(MAPA1DIST.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                    from MAPA1DIST
                    INNER JOIN CSOCIOS ON
                    MAPA1DIST.CODSOCIO = CSOCIOS.CODSOCIO
                    INNER JOIN CGRUPOS ON
                    MAPA1DIST.CODGRUPO = CGRUPOS.CODGRUPO 
                    WHERE MAPA1DIST.CODMAPA1 = {codigo}
                    order by MAPA1DIST.CODIGO";

                    var totdist = connection.Query<Mapa1DistDTO>(query);

                    var novodist1 = new Mapa1DistDTO
                    {
                        CODGRUPO = 0,
                        CODIGO = (totdist.Count()+1),
                        CODMAPA1 = codigo,
                        CODSOCIO = 0,
                        GRUPO = "TOTAIS",
                        NOME = "-",
                        PORCENTAGEM = 0,
                        PORCENTF = "-",
                        //****** removido o grupo de gestao do calculo .Where(x => x.CODGRUPO != 9) ******
                        //****** grupo de gestao deve ser separado em uma nova aba ******
                        ADIANTAMENTO = 0,
                        TOTAIS = totdist.Where(x => x.CODGRUPO != 9).Sum(x => x.TOTAIS),
                        VALORFORMAT = totdist.Where(x => x.CODGRUPO != 9).Sum(x => x.TOTAIS).ToString("N2", new CultureInfo("pt-BR"))
                    };

                    var dist1 = new List<Mapa1DistDTO>();
                    dist1 = totdist.ToList();
                    dist1.Add(novodist1);

                    //############## BUSCA DISTRIBUIÇÃO FUNDO COMUM ###########################################


                    //############## BUSCA DISTRIBUIÇÃO FUNDO COMUM CENTROS DE CUSTO ##########################
                    query = $@"SELECT *, 
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                    FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                    FROM MAPA1DISTCCUSTO 
                    WHERE CODMAPA1 = {codigo} 
                    ORDER BY 
                    CASE    
                    WHEN CODNUCLEO = 1 THEN 1    
                    WHEN CODNUCLEO = 5 THEN 2    
                    WHEN CODNUCLEO = 2 THEN 3    
                    WHEN CODNUCLEO = 6 THEN 4    
                    WHEN CODNUCLEO = 3 THEN 5    
                    WHEN CODNUCLEO = 7 THEN 6    
                    WHEN CODNUCLEO = 4 THEN 7    
                    WHEN CODNUCLEO = 8 THEN 8
                    WHEN CODNUCLEO = 13 THEN 9
                    END, nucleo,codsocio;";

                    var totdistcc = connection.Query<Mapa1DistCCDTO>(query);

                    var novodist1cc = new List<Mapa1DistCCDTO>();

                    novodist1cc = totdistcc.ToList();

                    var totaisPorNucleo = totdistcc
                    .GroupBy(m => m.CODNUCLEO)
                    .Select(grupo => new Mapa1DistCCDTO
                    {
                        CODIGO = (totdistcc.Count() + 1),
                        CODMAPA1 = codigo,
                        CODNUCLEO = grupo.Key,
                        VALOR = grupo.Sum(m => m.VALOR),
                        VALORFORMAT = grupo.Sum(m => m.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        PORCENT = grupo.Sum(m => m.PORCENT),
                        PORCENTF = grupo.Sum(m => m.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(g => g.CODNUCLEO)
                    .ToList();

                    foreach (var item in totaisPorNucleo.ToList())
                    {
                        novodist1cc.Add(item);
                    }


                    //############## BUSCA DISTRIBUIÇÃO FUNDO COMUM CENTROS DE CUSTO ##################################

                    //############## BUSCA DISTRIBUIÇÃO NUCLEOS PARTICIPAÇÕES ###########################################

                    query = $@"select 
                    MAPA2DIST.CODIGO, 
                    MAPA2DIST.CODMAPA2,
                    MAPA2DIST.CODSOCIO,
                    CSOCIOS.ADIANTAMENTO,
                    CSOCIOS.NOME,
                    MAPA2DIST.CODGRUPO,
                    CGRUPOS.DESCRICAO AS GRUPO,
                    MAPA2DIST.PORCENTAGEM,
                    FORMAT(MAPA2DIST.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                    MAPA2DIST.TOTAIS,
                    FORMAT(MAPA2DIST.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                    from MAPA2DIST
                    INNER JOIN CSOCIOS ON
                    MAPA2DIST.CODSOCIO = CSOCIOS.CODSOCIO
                    INNER JOIN CGRUPOS ON
                    MAPA2DIST.CODGRUPO = CGRUPOS.CODGRUPO 
                    WHERE MAPA2DIST.CODMAPA2 = {codigo} 
                    order by MAPA2DIST.CODIGO";

                    var totdist2 = connection.Query<Mapa2DistDTO>(query);

                    var novodist2 = new Mapa2DistDTO
                    {
                        CODGRUPO = 0,
                        CODIGO = (totdist2.Count() + 1),
                        CODMAPA2 = codigo,
                        CODSOCIO = 0,
                        GRUPO = "TOTAIS",
                        NOME = "-",
                        PORCENTAGEM = 0,
                        PORCENTF = "-",
                        ADIANTAMENTO = 0,
                        TOTAIS = totdist2.Sum(x => x.TOTAIS),
                        VALORFORMAT = totdist2.Sum(x => x.TOTAIS).ToString("N2", new CultureInfo("pt-BR"))

                    };

                    var dist2 = new List<Mapa2DistDTO>();
                    dist2 = totdist2.ToList();
                    dist2.Add(novodist2);

                    //############## BUSCA DISTRIBUIÇÃO NUCLEOS PARTICIPAÇÕES ###########################################


                    //############## BUSCA DISTRIBUIÇÃO NUCLEOS CENTROS DE CUSTO ###########################################
                    query = $@"SELECT *, 
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                    FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                    FROM MAPA2DISTCCUSTO 
                    WHERE CODMAPA2 = {codigo} 
                    ORDER BY 
                    CASE    
                    WHEN CODNUCLEO = 1 THEN 1    
                    WHEN CODNUCLEO = 5 THEN 2    
                    WHEN CODNUCLEO = 2 THEN 3    
                    WHEN CODNUCLEO = 6 THEN 4    
                    WHEN CODNUCLEO = 3 THEN 5    
                    WHEN CODNUCLEO = 7 THEN 6    
                    WHEN CODNUCLEO = 4 THEN 7    
                    WHEN CODNUCLEO = 8 THEN 8
                    WHEN CODNUCLEO = 13 THEN 9
                    END, nucleo,codsocio;";

                    var totdist2cc = connection.Query<Mapa2DistCCDTO>(query);

                    var novodist2cc = new List<Mapa2DistCCDTO>();

                    novodist2cc = totdist2cc.ToList();

                    var totaisPorNucleo2 = totdist2cc
                    .GroupBy(m => m.CODNUCLEO)
                    .Select(grupo => new Mapa2DistCCDTO
                    {
                        CODIGO = (totdistcc.Count() + 1),
                        CODMAPA2 = codigo,
                        CODNUCLEO = grupo.Key,
                        VALOR = grupo.Sum(m => m.VALOR),
                        VALORFORMAT = grupo.Sum(m => m.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        PORCENT = grupo.Sum(m => m.PORCENT),
                        PORCENTF = grupo.Sum(m => m.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(g => g.CODNUCLEO)
                    .ToList();

                    foreach (var item in totaisPorNucleo2.ToList())
                    {
                        novodist2cc.Add(item);
                    }


                    //############## BUSCA DISTRIBUIÇÃO NUCLEOS CENTROS DE CUSTO ###########################################


                    var result = new Mapa1Participacoes
                    {
                        MAPA1 = mapa1.FirstOrDefault(),
                        TOTAIS = listaOrdenada.ToList(),
                        CENTROSCUSTO = totcentroscusto.ToList(),
                        DISTRIB = dist1,
                        DISTRIBCC = novodist1cc.ToList(),
                        DISTRIB2 = dist2.ToList(),
                        DISTRIB2CC = novodist2cc.ToList(),
                    };

                    var lstResult = new List<Mapa1Participacoes>();

                    lstResult.Add(result);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<Mapa1Participacoes>
                    {
                        IsOk = true,
                        Error = "",
                        Data = lstResult
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<Mapa1Participacoes>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDto AtualizarMapa1(Mapa1DTO Mapa1)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update MAPA1 set " +
                        "DTINICIAL = @DTINICIAL," +
                        "DTFINAL = @DTFINAL," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODIGO = @CODIGO";

                    var tipo = new
                    {
                        CODIGO = Mapa1.CODIGO,
                        DTINICIAL = Mapa1.DTINICIAL,
                        DTFINAL = Mapa1.DTFINAL,
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                    };

                    var result = connection.Execute(query, tipo);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        public ResponseDto FecharMapa(Mapa1DTO Mapa1)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    connection.Open();
                    using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                    var dataFechamento = DateTime.Now;
                    var faixas = connection.QuerySingle<string>(
                        "SELECT (SELECT CODPROVISAO, VALOR, PERCENTUAL, DATA FROM CPROVISOESVALORES WITH (HOLDLOCK) " +
                        "WHERE DATA <= @DataReferencia ORDER BY DATA, VALOR, CODPROVISAO FOR JSON PATH)",
                        new { DataReferencia = dataFechamento.Date }, transaction);
                    var query = "update MAPA1 set " +
                        "FECHADO = @FECHADO," +
                        "ESCOLHIDO = @ESCOLHIDO," +
                        "IR_FAIXAS = @IR_FAIXAS," +
                        "IR_FAIXAS_ESTIMADAS = 0," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where CODIGO = @CODIGO AND FECHADO = 0";

                    var tipo = new
                    {
                        CODIGO = Mapa1.CODIGO,
                        FECHADO = true,
                        ESCOLHIDO = true,
                        IR_FAIXAS = faixas,
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = dataFechamento,
                    };

                    var result = connection.Execute(query, tipo, transaction);
                    if (result != 1)
                        return new ResponseDto { IsOk = false, Error = "Mapa não encontrado ou já está fechado." };

                    query = "update MAPA1 set " +
                        "FECHADO = @FECHADO," +
                        "ESCOLHIDO = @ESCOLHIDO," +
                        "IR_FAIXAS = CASE WHEN FECHADO = 0 OR IR_FAIXAS IS NULL THEN @IR_FAIXAS ELSE IR_FAIXAS END," +
                        "IR_FAIXAS_ESTIMADAS = CASE WHEN FECHADO = 0 THEN 0 WHEN IR_FAIXAS IS NULL THEN 1 ELSE IR_FAIXAS_ESTIMADAS END," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  DTINICIAL >= @DTINICIAL AND DTFINAL < @DTFINAL and CODIGO <> @CODIGO";

                    var tipo2 = new
                    {
                        CODIGO = Mapa1.CODIGO,
                        FECHADO = true,
                        ESCOLHIDO = false,
                        IR_FAIXAS = faixas,
                        DTINICIAL = Convert.ToDateTime(Mapa1.DTINICIAL),
                        DTFINAL = Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1),
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = dataFechamento,
                    };

                    result = connection.Execute(query, tipo2, transaction);

                    transaction.Commit();

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        public ResponseDto ReabrirMapa(Mapa1DTO Mapa1)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                   var query = "update MAPA1 set " +
                        "FECHADO = @FECHADO," +
                        "ESCOLHIDO = @ESCOLHIDO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  DTINICIAL >= @DTINICIAL AND DTFINAL < @DTFINAL";

                    var tipo = new
                    {
                        FECHADO = false,
                        ESCOLHIDO = false,
                        DTINICIAL = Convert.ToDateTime(Mapa1.DTINICIAL),
                        DTFINAL = Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1),
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                    };

                   var result = connection.Execute(query, tipo);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        public ResponseDto CadastrarMapa1(Mapa1DTO Mapa1)
        {
            bool ok = true;
            //string erro = "";
            var totais = new Mapa1TotaisDTO();

            

            using var connection = _context.CreateConnection();
            {
                try
                {
                    var fechados = VerificarMapaFechado(Mapa1);
                    if (!fechados.IsOk)
                    {
                        return fechados;
                    }

                    //################ NOTAS EMITIDAS ################

                    // inclui o filtro de notas emitidas e baixadas no mês de competência incluindo repasse
                    var lstNotasEmitidas = NotasEmitidas(Mapa1, auxCalculo);
                    if (!(lstNotasEmitidas.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstNotasEmitidas.Error
                        };
                    }

                    // #################################################

                    //################ NOTAS BLOQUEADAS ################

                    // inclui o filtro de notas emitidas no mês de competência mas não baixadas incluindo repasse
                    var lstNotasBloqueadas = NotasBloqueadas(Mapa1, auxCalculo);
                    if (!(lstNotasBloqueadas.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstNotasBloqueadas.Error
                        };
                    }

                    //##################################################

                    //################# NOTAS LIBERADAS ################

                    // inclui o filtro de notas emitidas antes do mês de competência mas baixadas no mês de competência incluindo repasse
                    var lstNotasLiberadas = NotasLiberadas(Mapa1, auxCalculo);
                    if (!(lstNotasLiberadas.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstNotasLiberadas.Error
                        };
                    }
                    //###################################################

                    //################# REPASSES ###################

                    var lstCalculoRepasses = Repasses(auxCalculo);
                    if (!(lstCalculoRepasses.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalculoRepasses.Error
                        };
                    }
                    //###################################################

                    //############## OUTRAS RECEITAS ########################

                    var lstOutrasReceitas = OutrasReceitas(Mapa1, auxCalculo);
                    if (!(lstOutrasReceitas.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstOutrasReceitas.Error
                        };
                    }
                    //#################################################

                    //################# RECEITA BRUTA COM REPASSE ###################

                    var lstCalcularReceitaBrutaComRepasse = CalcularReceitaBrutaComRepasseIncluso(auxCalculo);
                    if (!(lstCalcularReceitaBrutaComRepasse.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalcularReceitaBrutaComRepasse.Error
                        };
                    }
                    //###################################################

                    //################# RECEITA BRUTA SEM REPASSE ###################

                    var lstCalcularReceitaBrutaSemRepasse = CalcularReceitaBrutaSemRepasse(auxCalculo);
                    if (!(lstCalcularReceitaBrutaSemRepasse.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalcularReceitaBrutaSemRepasse.Error
                        };
                    }
                    //###################################################

                    //################# IMPOSTOS ###################

                    var lstCalculoImpostos = CalcularImpostos(Mapa1, auxCalculo);
                    if (!(lstCalculoImpostos.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalculoImpostos.Error
                        };
                    }
                    //###################################################

                    //############## CALCULO RECEITA LIQUIDA ########################

                    var lstCalculoReceitaLiquida = CalcularReceitaLiquida(auxCalculo);
                    if (!(lstCalculoReceitaLiquida.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalculoReceitaLiquida.Error
                        };
                    }
                    //###############################################################

                    //############## DESPESAS ########################

                    var lstCalculoDespesas = Despesas(Mapa1,auxCalculo);
                    if (!(lstCalculoDespesas.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalculoDespesas.Error
                        };
                    }
                    //#################################################

                    //############## CALCULO RESULTADO LIQUIDO ########################

                    var lstCalculoResultadoLiquido = CalcularResultadoLiquido(auxCalculo);
                    if (!(lstCalculoResultadoLiquido.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalculoResultadoLiquido.Error
                        };
                    }
                    //#################################################################

                    //############## FUNDO DE RESERVA, GESTÃO E ALUGUEL ###############

                    var lstFundoReservaGestaoAluguel = CalcularFundoReservaGestaoAluguel(auxCalculo);
                    if (!(lstFundoReservaGestaoAluguel.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstFundoReservaGestaoAluguel.Error
                        };
                    }
                    //#################################################################  

                    //############# DISTRIBUIÇÃO SÓCIOS FUNDO, GESTÃO E ALUGUEL ##############
                    // distribuição do destaque de 13,30% entre os sócios de gestao

                    var lstDistribuicaoFundoGestaoAluguel = CalcularDistribuicaoSociosFundoGestaoAluguel(auxCalculo);
                    if (!(lstDistribuicaoFundoGestaoAluguel.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstDistribuicaoFundoGestaoAluguel.Error
                        };
                    }

                    //#######################################################################

                    //############ FUNDOS DE CUSTEIO DE DESPESAS EXTRAORDINARIAS ######
                    var lstFundoCusteioDespExtr = CalcularFundoCusteioDespesasExtra(auxCalculo);
                    if (!(lstFundoCusteioDespExtr.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstFundoCusteioDespExtr.Error
                        };
                    }
                    //#################################################################

                    //############## RESULTADO LIQUIDO A DISTRIBUIR ###############

                    var lstTotalaDistribuir = CalcularResultadoLiquidoaDistribuir(auxCalculo);
                    if (!(lstTotalaDistribuir.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstTotalaDistribuir.Error
                        };
                    }
                    //#################################################################  

                    //#################### DISTRIBUIÇÃO FUNDO COMUM ####################CalcularTotalDistribuirNucleos

                    var lstCalcularTotalDistribuirFundoComum = CalcularTotalDistribuirFundoComum(auxCalculo);
                    if (!(lstCalcularTotalDistribuirFundoComum.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalcularTotalDistribuirFundoComum.Error
                        };
                    }

                    //#######################################################################

                    //#################### DISTRIBUIÇÃO NUCLEOS ####################

                    var lstCalcularTotalDistribuirNucleos = CalcularTotalDistribuirNucleos(auxCalculo);
                    if (!(lstCalcularTotalDistribuirNucleos.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstCalcularTotalDistribuirNucleos.Error
                        };
                    }

                    //#######################################################################

                    //############# DISTRIBUIÇÃO SÓCIOS FUNDO COMUM ##############

                    var lstDistribuicaoSociosFundoComum = CalcularDistribuicaoSociosFundoComum(auxCalculo);
                    if (!(lstDistribuicaoSociosFundoComum.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstDistribuicaoSociosFundoComum.Error
                        };
                    }

                    //#######################################################################

                    //############# DISTRIBUIÇÃO SÓCIOS NUCLEOS ##############

                    var lstDistribuicaoSociosNucleos = CalcularDistribuicaoSociosNucleos(auxCalculo);
                    if (!(lstDistribuicaoSociosNucleos.IsOk))
                    {
                        if (auxCalculo.CodNovoMapa != 0) DeletarMapa1(auxCalculo.CodNovoMapa);
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = lstDistribuicaoSociosFundoComum.Error
                        };
                    }

                    //#######################################################################


                    var query = $"update MAPA1 set " +
                            $"RECEITABRUTA = @RECEITABRUTA, " +
                            $"RECEITALIQUIDA = @RECEITALIQUIDA, " +
                            $"BASEIMPOSTOS = @BASEIMPOSTOS " +
                            $"WHERE CODIGO = @CODIGO";

                    var par = new
                    {
                        RECEITABRUTA = auxCalculo.TotalNotasEmitidas,
                        RECEITALIQUIDA = auxCalculo.TotalReceitaLiquida,
                        BASEIMPOSTOS = auxCalculo.TotalReceitaBruta,
                        CODIGO = auxCalculo.CodNovoMapa
                    };

                    var btt = connection.Execute(query, par);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = ok,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    DeletarMapa1(_CodNovoMapa);
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        public ResponseDto DeletarMapa1(int codigo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete MAPA1 where CODIGO = {codigo}";
                    var result = connection.Execute(query);

                    query = $"delete MAPA1CCUSTO where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1DIST where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1DISTCCUSTO where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1TOTAIS where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA2DIST where CODMAPA2 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA2DISTCCUSTO where CODMAPA2 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete RMAPACPAGAR where IDMAPA = {codigo}";
                    result = connection.Execute(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        private ResponseDto VerificarMapaFechado(Mapa1DTO mapa)
        {
            var fechados = Helper.DLookup<Mapa1DTO>("MAPA1",
                        $"DTINICIAL >= '{mapa.DTINICIAL}' and " +
                        $"DTFINAL < '{Convert.ToDateTime(mapa.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}'");

            foreach (var x in fechados)
            {
                if (x.FECHADO)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = "Não Foi Possível Gerar o Mapa, Este Período Já Está Fechado."
                    };
                }
            }

            return new ResponseDto
            {
                IsOk = true,
                Error = ""
            };
        }


        //################### FUNÇÕES PARA CALCULO DA DISTRIBUIÇÃO DOS SOCIOS ########################

        private ResponseDtoWithData<Mapa1CentroCustoDTO> NotasEmitidas(Mapa1DTO mapa, AuxCalculoMapaDTO auxCalculoMapa)
        {
            var notas = Helper.DLookup<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                        $"EMISSAONF >= '{mapa.DTINICIAL}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(mapa.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}' and " +
                        $"not EMISSAONF is null");

            if (notas.Count() == 0)
            {
                return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                {
                    IsOk = false,
                    Error = "Não Foram Encontradas Notas Fiscais Emitidas Para o Período Selecionado.",
                    Data = new List<Mapa1CentroCustoDTO>()
                };
            }

           
            using var connection = _context.CreateConnection();
            {
                try
                {
                    auxCalculoMapa.CentrosCusto = notas.OrderBy(x => x.CENTROCUSTO).GroupBy(x => x.CENTROCUSTO)
                    .Select(g => new AuxCentrosCustoDTO
                    {
                        CODNUCLEO = g.Key,
                        NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                    })
                    .ToList();

                    var _mapa = new
                    {
                        DTINICIAL = mapa.DTINICIAL,
                        DTFINAL = mapa.DTFINAL,
                        CODUSUARIOCAD = mapa.CODUSUARIOCAD,
                        DTCRIACAO = DateTime.Now,
                    };

                    auxCalculoMapa.CodNovoMapa = connection.QuerySingle<int>(auxCalculoMapa.queryInsertIntoMAPA1, _mapa);

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1",
                        TOTAIS = 0
                    };
                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);



                    var TotalNotasEmitidas = notas.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));


                    totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1.1",
                        TOTAIS = TotalNotasEmitidas
                    };

                    res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    var CentrosCustoNotasEmitidas = notas.GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "1.1",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / TotalNotasEmitidas, 14),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();

                    //Repasse agora e um nucleo nao mais uma conta gerencial
                    /*var CentrosCustoRepasse = notas.Where(x => x.CENTROCUSTO == "13").GroupBy(x => x.CENTROCUSTO)
                       .Select(g => new Mapa1CentroCustoDTO
                       {
                           VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                           PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / TotalNotasEmitidas, 14),
                           //Registros = g.ToList() // Lista de registros do grupo
                       }).OrderBy(y => y.CODNUCLEO)
                       .ToList();

                    var NucleoCivel = CentrosCustoNotasEmitidas.FirstOrDefault(c => c.CODNUCLEO == "1");

                    if (NucleoCivel != null && CentrosCustoRepasse.Count() > 0)
                    {
                        foreach (var item in CentrosCustoRepasse)
                        {
                            NucleoCivel.VALOR += item.VALOR;
                            NucleoCivel.PORCENT += item.PORCENT;
                        }
                    }*/


                    res = connection.Execute(auxCalculoMapa.insertCcusto, CentrosCustoNotasEmitidas);


                    auxCalculoMapa.lstNotasEmitidas = notas;
                    auxCalculoMapa.TotalNotasEmitidas = TotalNotasEmitidas;
                    //auxCalculoMapa.TotalNotasEmitidasSemRepasse = notas.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));
                    auxCalculoMapa.CentrosCustoNotasEmitidas = CentrosCustoNotasEmitidas;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CentrosCustoNotasEmitidas
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }

            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> NotasBloqueadas(Mapa1DTO mapa, AuxCalculoMapaDTO auxCalculoMapa)
        {
           var lstNotasBloqueadas = Helper.DLookup<CReceberDTO>("HCRECEBER",
                     $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                     $"(EMISSAONF >= '{mapa.DTINICIAL}' and " +
                     $"EMISSAONF < '{Convert.ToDateTime(mapa.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') and " +
                     $"not EMISSAONF is null and " +
                     $"(DTBAIXA IS NULL OR DTBAIXA > '{mapa.DTFINAL}') ;");

            using var connection = _context.CreateConnection();
            {
                try
                {
                    var TotalNotasBloqueadas = lstNotasBloqueadas.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                    var CentrosCustoNotasBloqueadas = lstNotasBloqueadas.GroupBy(x => x.CENTROCUSTO)
                    .Select(g => new Mapa1CentroCustoDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1.2",
                        CODNUCLEO = g.Key,
                        NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                        VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                        PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / TotalNotasBloqueadas, 14),
                        //Registros = g.ToList() // Lista de registros do grupo
                    }).OrderBy(y => y.CODNUCLEO)
                    .ToList();

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1.2",
                        TOTAIS = TotalNotasBloqueadas
                    };

                    var res = connection.Execute(auxCalculo.insertTotais, totais);
                    res = connection.Execute(auxCalculo.insertCcusto, CentrosCustoNotasBloqueadas);

                    auxCalculoMapa.TotalNotasBloqueadas = TotalNotasBloqueadas; 
                    auxCalculoMapa.CentrosCustoNotasBloqueadas = CentrosCustoNotasBloqueadas;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CentrosCustoNotasBloqueadas
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> NotasLiberadas(Mapa1DTO mapa, AuxCalculoMapaDTO auxCalculoMapa)
        {

            var lstNotasLiberadas = Helper.DLookup<CReceberDTO>("HCRECEBER",
                            $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                            $"(DTBAIXA >= '{mapa.DTINICIAL}' AND DTBAIXA < '{Convert.ToDateTime(mapa.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $"AND EMISSAONF < '{mapa.DTINICIAL}' and " +
                            $"not EMISSAONF is null" +
                            $"");

            using var connection = _context.CreateConnection();
            {

                try
                {
                    var TotalNotasLiberadas = lstNotasLiberadas.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                    var CentrosCustoNotasLiberadas = lstNotasLiberadas.GroupBy(x => x.CENTROCUSTO)
                    .Select(g => new Mapa1CentroCustoDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1.3",
                        CODNUCLEO = g.Key,
                        NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                        VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                        PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / TotalNotasLiberadas, 14),
                        //Registros = g.ToList() // Lista de registros do grupo
                    }).OrderBy(y => y.CODNUCLEO)
                    .ToList();

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "1.3",
                        TOTAIS = TotalNotasLiberadas
                    };

                    var res = connection.Execute(auxCalculo.insertTotais, totais);
                    res = connection.Execute(auxCalculo.insertCcusto, CentrosCustoNotasLiberadas);

                    auxCalculo.TotalNotasLiberadas = TotalNotasLiberadas;
                    auxCalculo.CentrosCustoNotasLiberadas = CentrosCustoNotasLiberadas;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CentrosCustoNotasLiberadas
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<OutrasReceitasDTO> OutrasReceitas(Mapa1DTO mapa, AuxCalculoMapaDTO auxCalculoMapa)
        {

            var OutrasReceitas = _IOutrasReceitas.GetAllOutrasReceitas(mapa.DTINICIAL, mapa.DTFINAL);

            if (OutrasReceitas != null && OutrasReceitas.IsOk && OutrasReceitas.Data.Count() > 0)
            {
                using var connection = _context.CreateConnection();
                {
                    try
                    {
                        auxCalculoMapa.OutrasReceitas = OutrasReceitas.Data.ToList();

                        foreach (var centros in auxCalculoMapa.CentrosCusto)
                        {
                            var receita = auxCalculoMapa.OutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "1" || x.CGERENCIAL.StartsWith("1."))).ToList();
                            if (receita.Count() > 0)
                            {
                                foreach (var rec in receita)
                                {
                                    var totais = new Mapa1TotaisDTO
                                    {
                                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                        CGERENCIAL = rec.CGERENCIAL,
                                        TOTAIS = Decimal.Round(Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture), 14),
                                    };

                                    var rot = connection.Execute(auxCalculoMapa.insertTotais, totais);



                                    var otrCC = new Mapa1CentroCustoDTO
                                    {
                                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                        CGERENCIAL = rec.CGERENCIAL,
                                        CODNUCLEO = rec.CODNUCLEO,
                                        NUCLEO = rec.NUCLEO ?? "SEM DESCRIÇÃO",
                                        VALOR = Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture),
                                        PORCENT = Convert.ToDecimal(rec.PORCENT)
                                        //Registros = g.ToList() // Lista de registros do grupo
                                    };

                                    rot = connection.Execute(auxCalculoMapa.insertCcusto, otrCC);
                                }

                                for (var i = 0; i < receita.Count(); i++)
                                {
                                    auxCalculoMapa.TotalOutrasReceitas += Convert.ToDecimal(receita[i].VALOR);
                                }
                            }
                        }
                    }
                    catch (SqlException e)
                    {
                        return new ResponseDtoWithData<OutrasReceitasDTO>
                        {
                            IsOk = false,
                            Error = $"{e.Message}",
                            Data = new List<OutrasReceitasDTO>()
                        };
                    }
                }
            }

            return new ResponseDtoWithData<OutrasReceitasDTO>
            {
                IsOk = true,
                Error = string.Empty,
                Data = auxCalculoMapa.OutrasReceitas
            };
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> Repasses(AuxCalculoMapaDTO auxCalculoMapa)
        {

            using var connection = _context.CreateConnection();
            {

                try
                {
                    auxCalculoMapa.lstImpostos = connection.Query<ImpostosDTO>(auxCalculoMapa.queryImpostos).ToList();
                    auxCalculoMapa.TotalRepasse = auxCalculoMapa.lstNotasEmitidas.Where(x => x.CENTROCUSTO == "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));
                    /*//auxCalculoMapa.CentrosCustoRepasse = auxCalculoMapa.lstNotasEmitidas.Where(x => x.CENTROCUSTO == "13").GroupBy(x => x.CENTROCUSTO)
                    //            .Select(g => new Mapa1CentroCustoDTO
                    //            {
                    //                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                    //                CGERENCIAL = "1.4",
                    //                CODNUCLEO = "1",
                    //                NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                    //                VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                    //                PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / auxCalculoMapa.TotalNotasEmitidas, 14),
                    //                //Registros = g.ToList() // Lista de registros do grupo
                    //            }).OrderBy(y => y.CODNUCLEO)
                    //            .ToList();

                    //decimal VRepasse = 0;
                    //decimal tribret = 0;

                    //var itemEspecifico = auxCalculoMapa.CentrosCustoNotasEmitidas.FirstOrDefault(c => c.CODNUCLEO == "1");
                    //if (itemEspecifico != null && auxCalculoMapa.CentrosCustoRepasse.Count() > 0)
                    //{

                    //    VRepasse = auxCalculoMapa.CentrosCustoRepasse.Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                    //    var totais = new Mapa1TotaisDTO
                    //    {
                    //        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                    //        CGERENCIAL = "1.4",
                    //        TOTAIS = VRepasse
                    //    };

                    //    var rep = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    //    var repasseCC = new Mapa1CentroCustoDTO
                    //    {
                    //        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                    //        CGERENCIAL = "1.4",
                    //        CODNUCLEO = itemEspecifico.CODNUCLEO,
                    //        NUCLEO = itemEspecifico.NUCLEO ?? "SEM DESCRIÇÃO",
                    //        VALOR = VRepasse,
                    //        PORCENT = 0,
                    //        //Registros = g.ToList() // Lista de registros do grupo
                    //    };

                    //    rep = connection.Execute(auxCalculoMapa.insertCcusto, repasseCC);

                    //    var RepasseAliquotas = auxCalculoMapa.lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == true && x.FUNDO == false);
                    //    var totAliq = RepasseAliquotas.Sum(x => Convert.ToDecimal(x.ALIQUOTA, CultureInfo.InvariantCulture));

                    //    tribret = VRepasse * (totAliq / 100);
                    //    totais = new Mapa1TotaisDTO
                    //    {
                    //        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                    //        CGERENCIAL = "1.5",
                    //        TOTAIS = tribret
                    //    };

                    //    rep = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    //    repasseCC = new Mapa1CentroCustoDTO
                    //    {
                    //        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                    //        CGERENCIAL = "1.5",
                    //        CODNUCLEO = itemEspecifico.CODNUCLEO,
                    //        NUCLEO = itemEspecifico.NUCLEO ?? "SEM DESCRIÇÃO",
                    //        VALOR = tribret,
                    //        PORCENT = 0,
                    //        //Registros = g.ToList() // Lista de registros do grupo
                    //    };

                    //    rep = connection.Execute(auxCalculoMapa.insertCcusto, repasseCC);

                    //    auxCalculoMapa.TotalRepasse = VRepasse;
                    //    auxCalculoMapa.ImpostosSobreRepasse = tribret;

                    //}*/

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Data = auxCalculoMapa.CentrosCustoRepasse
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularReceitaBrutaComRepasseIncluso(AuxCalculoMapaDTO auxCalculoMapa)
        {

            using var connection = _context.CreateConnection();
            {
                try
                {
                    var TotalBaseCalcImpostos = auxCalculoMapa.TotalNotasEmitidas + auxCalculoMapa.TotalNotasLiberadas - auxCalculoMapa.TotalNotasBloqueadas;

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "2.1",
                        TOTAIS = TotalBaseCalcImpostos
                    };

                    var ReceitaBruta = new List<Mapa1CentroCustoDTO>();

                    decimal soma = 0;

                    foreach (var centros in auxCalculoMapa.CentrosCusto)
                    {
                        var ReceitaTotal = auxCalculoMapa.CentrosCustoNotasEmitidas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                        var ReceitaBloqueada = auxCalculoMapa.CentrosCustoNotasBloqueadas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                        var ReceitaLiberada = auxCalculoMapa.CentrosCustoNotasLiberadas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                        var valor = (ReceitaTotal + ReceitaLiberada) - ReceitaBloqueada;
                        var porcent = Decimal.Round((valor / TotalBaseCalcImpostos) * 100, 14);

                        soma += valor;

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "2.1",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            VALOR = valor,
                            PORCENT = porcent
                        };

                        ReceitaBruta.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);
                    res = connection.Execute(auxCalculo.insertCcusto, ReceitaBruta);

                    auxCalculo.TotalReceitaBruta = TotalBaseCalcImpostos;
                    auxCalculo.CentrosCustoReceitaBruta = ReceitaBruta;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = ReceitaBruta
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularReceitaBrutaSemRepasse(AuxCalculoMapaDTO auxCalculoMapa)
        {

            using var connection = _context.CreateConnection();
            {
                try
                {
                    var TotalBaseCalcImpostosLiq = (auxCalculoMapa.TotalNotasEmitidas + auxCalculoMapa.TotalNotasLiberadas + auxCalculoMapa.TotalOutrasReceitas + 
                        auxCalculoMapa.ImpostosSobreRepasse - auxCalculoMapa.TotalNotasBloqueadas);

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "2",
                        TOTAIS = TotalBaseCalcImpostosLiq
                    };

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    var BaseImpostosLiq = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto)
                    {

                        var ReceitaTotal = auxCalculoMapa.CentrosCustoNotasEmitidas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                        var ReceitaBloqueada = auxCalculoMapa.CentrosCustoNotasBloqueadas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                        var ReceitaLiberada = auxCalculoMapa.CentrosCustoNotasLiberadas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                        decimal vliqrepasse = 0;
                        decimal porcliqvrepasse = 0;
                        decimal vliqoutrec = 0;

                        foreach (var item in auxCalculoMapa.OutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "1" || x.CGERENCIAL.StartsWith("1."))))
                        {
                            vliqoutrec += Convert.ToDecimal(item.VALOR);
                        }

                        foreach (var item in auxCalculoMapa.CentrosCustoRepasse.Where(x => x.CODNUCLEO == centros.CODNUCLEO))
                        {
                            var RepasseAliquotas = auxCalculoMapa.lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == true && x.FUNDO == false);
                            var totAliq = RepasseAliquotas.Sum(x => Convert.ToDecimal(x.ALIQUOTA, CultureInfo.InvariantCulture));
                            vliqrepasse += item.VALOR;
                            porcliqvrepasse += totAliq;
                        }

                        porcliqvrepasse = vliqrepasse * (porcliqvrepasse / 100);

                        var valor = (ReceitaTotal + ReceitaLiberada + porcliqvrepasse + vliqoutrec) - ReceitaBloqueada - vliqrepasse;
                        var porcent = Decimal.Round((valor / TotalBaseCalcImpostosLiq) * 100, 14);

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "2",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            VALOR = valor,
                            PORCENT = porcent
                        };

                        BaseImpostosLiq.Add(calculo);
                    }

                    res = connection.Execute(auxCalculoMapa.insertCcusto, BaseImpostosLiq);

                    auxCalculoMapa.TotalNotasEmitidasLiq = TotalBaseCalcImpostosLiq;
                    auxCalculoMapa.CentrosCustoNotasEmitidasLiq = BaseImpostosLiq;


                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = BaseImpostosLiq
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularImpostos(Mapa1DTO Mapa1, AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {

                    var totaisImpostos = new List<Mapa1TotaisDTO>();
                    var totaisImpostosCCusto = new List<Mapa1CentroCustoDTO>();
                    var totais = new Mapa1TotaisDTO();
                    var TotalBaseCalcImpostos = auxCalculo.TotalReceitaBruta;
                    var BaseImpostos = auxCalculo.CentrosCustoReceitaBruta;

                    //************* CALCULO SOBRE BASE DE IMPOSTOS ***********************

                    var ImpostosAliquotas = auxCalculoMapa.lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == false && x.FUNDO == false);

                    foreach (var imp in ImpostosAliquotas)
                    {
                        var aliquota = (Convert.ToDecimal(imp.ALIQUOTA, CultureInfo.InvariantCulture) / 100);
                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = imp.CGERENCIAL,
                            CODIMPOSTO = imp.CODIMPOSTO,
                            IMPOSTO = imp.DESCRICAO,
                            PARTIC = (aliquota * 100),
                            TOTAIS = decimal.Round(TotalBaseCalcImpostos * aliquota, 14)
                        };

                        totaisImpostos.Add(totais);
                    }

                    //********************************************************************

                    //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                    var lstReceitas = _IReceitasFinanceiras.GetAllRendimentos(Mapa1.DTINICIAL, Mapa1.DTFINAL);

                    if (lstReceitas.Data.Count() > 0)
                    {
                        var totalReceitasFinanc = lstReceitas.Data.Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));

                        ImpostosAliquotas = auxCalculoMapa.lstImpostos.Where(x => x.RECEITAS == true && x.REPASSE == false && x.FUNDO == false).ToList();

                        foreach (var imp in ImpostosAliquotas)
                        {
                            var aliquota = (Convert.ToDecimal(imp.ALIQUOTA, CultureInfo.InvariantCulture) / 100);
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = imp.CGERENCIAL,
                                CODIMPOSTO = imp.CODIMPOSTO,
                                IMPOSTO = imp.DESCRICAO,
                                PARTIC = (aliquota * 100),
                                TOTAIS = decimal.Round(totalReceitasFinanc * aliquota, 14)
                            };

                            totaisImpostos.Add(totais);
                        }
                    }

                    //********************************************************************

                    //************* CALCULO PARA OS NUCLEOS ******************************

                    foreach (var centros in auxCalculoMapa.CentrosCusto)
                    {
                        foreach (var imp in totaisImpostos)
                        {
                            foreach (var bimp in BaseImpostos.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                            {
                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                    CGERENCIAL = imp.CGERENCIAL,
                                    CODIMPOSTO = imp.CODIMPOSTO,
                                    IMPOSTO = imp.IMPOSTO,
                                    CODNUCLEO = bimp.CODNUCLEO,
                                    NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                    VALOR = decimal.Round(imp.TOTAIS * (bimp.PORCENT / 100), 14),
                                    PORCENT = bimp.PORCENT
                                };

                                totaisImpostosCCusto.Add(calculo);
                            }
                        }
                    }

                    //********************************************************************

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totaisImpostos);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, totaisImpostosCCusto);

                    auxCalculo.TotalImpostosSobreReceitaBruta = totaisImpostos;
                    auxCalculo.CentrosCustoImpostosSobreReceitaBruta = totaisImpostosCCusto;


                    //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                    var TotalBaseCalcImpostosLiq = auxCalculoMapa.TotalNotasEmitidasLiq;
                    var BaseImpostosLiq = auxCalculoMapa.CentrosCustoNotasEmitidasLiq;

                    var totalizadorImpostos = new List<Mapa1TotaisDTO>();
                    var totalizadorImpostosCCusto = new List<Mapa1CentroCustoDTO>();

                    var cgerenciais = new Dictionary<int, string>
                                        {
                                            {1, "2.2"},
                                            {2, "2.3"},
                                            {3, "2.4"}
                                        };

                    foreach (var cgr in cgerenciais)
                    {
                        var ti = totaisImpostos.Where(x => x.CGERENCIAL == cgr.Value).Sum(x => x.TOTAIS);
                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = $"{cgr.Value}.1",
                            TOTAIS = ti,
                            PARTIC = decimal.Round(((ti * 100) / TotalBaseCalcImpostosLiq), 14)
                        };

                        totalizadorImpostos.Add(totais);

                        foreach (var bimp in auxCalculoMapa.CentrosCusto)
                        {
                            var somaImpostos = totaisImpostosCCusto.Where(x => x.CODNUCLEO == bimp.CODNUCLEO && x.CGERENCIAL == cgr.Value).Sum(x => x.VALOR);
                            var bi = BaseImpostosLiq.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = $"{cgr.Value}.1",
                                CODNUCLEO = bimp.CODNUCLEO,
                                NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round(((somaImpostos * 100) / bi), 14),
                                VALOR = decimal.Round(somaImpostos, 14),
                            };

                            totalizadorImpostosCCusto.Add(calculo);
                        }
                    }

                    //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                    res = connection.Execute(auxCalculoMapa.insertTotais, totalizadorImpostos);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, totalizadorImpostosCCusto);


                    auxCalculoMapa.totalizadorImpostos = totalizadorImpostos;
                    auxCalculoMapa.totalizadorImpostosCCusto = totalizadorImpostosCCusto;


                    var TotalGeralImpostos = totalizadorImpostos.Sum(x => x.TOTAIS);

                    totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "2.5",
                        TOTAIS = TotalGeralImpostos
                    };

                    var TotalGeralImpostosCC = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto)
                    {
                        var valorGeralImpostoCC = totalizadorImpostosCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                        var porcent = Decimal.Round((valorGeralImpostoCC * 100) / TotalGeralImpostos, 14);

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "2.5",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            VALOR = valorGeralImpostoCC,
                            PORCENT = porcent
                        };

                        TotalGeralImpostosCC.Add(calculo);
                    }

                    res = connection.Execute(auxCalculoMapa.insertTotais, totais);
                    res = connection.Execute(auxCalculo.insertCcusto, TotalGeralImpostosCC);


                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = totaisImpostosCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularReceitaLiquida(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {

                    var TotalBaseCalcImpostosLiq = auxCalculoMapa.TotalNotasEmitidasLiq;
                    var BaseImpostosLiq = auxCalculoMapa.CentrosCustoNotasEmitidasLiq;
                    var totaisImpostos = auxCalculo.TotalImpostosSobreReceitaBruta;
                    var totaisImpostosCCusto = auxCalculo.CentrosCustoImpostosSobreReceitaBruta;

                    var totaisRecLiqCCusto = new List<Mapa1CentroCustoDTO>();

                    //TotalBaseCalcImpostos = TotalBaseCalcImpostos + tribret - VRepasse;

                    var totReceitaLiquida = decimal.Round(TotalBaseCalcImpostosLiq, 14) - totaisImpostos.Sum(x => x.TOTAIS);

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "3",
                        TOTAIS = totReceitaLiquida
                    };

                    foreach (var bimp in auxCalculoMapa.CentrosCusto)
                    {
                        var somaImpostos = totaisImpostosCCusto.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                        var totImpostosCCusto = BaseImpostosLiq.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "3",
                            CODNUCLEO = bimp.CODNUCLEO,
                            NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = decimal.Round((decimal.Round((totImpostosCCusto - somaImpostos), 2) * 100) / totReceitaLiquida, 2),
                            VALOR = decimal.Round((totImpostosCCusto - somaImpostos), 14),
                        };

                        totaisRecLiqCCusto.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);
                    res = connection.Execute(auxCalculoMapa.insertCcusto, totaisRecLiqCCusto);


                    auxCalculoMapa.TotalReceitaLiquida = totReceitaLiquida;
                    auxCalculoMapa.CentrosCustoReceitaLiquida = totaisRecLiqCCusto;
                    auxCalculoMapa.RepasseLiquido = totaisRecLiqCCusto.Where(x => x.CODNUCLEO == "13").FirstOrDefault().VALOR;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = totaisRecLiqCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> Despesas(Mapa1DTO Mapa1, AuxCalculoMapaDTO auxCalculoMapa)
        {

            var lstContasPagar = Helper.DLookup<CPagarDTO>("HCPAGAR",
                            $"DELETED = 0 AND CANCELADO = 'NÃO' AND EXCLUIRCALCULO = 0 AND " +
                            $"(DTVENCIMENTO >= '{Mapa1.DTINICIAL}' AND DTVENCIMENTO < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $";");

            using var connection = _context.CreateConnection();
            {

                try
                {
                    /*//############## GERA RELAÇÃO ENTRE MAPA E CONTAS A PAGAR ################

                    var qryrel = "INSERT INTO RMAPACPAGAR (IDMAPA, IDCPAGAR) VALUES (@IDMAPA, @IDCPAGAR)";
                    var parametros = lstContasPagar.Select(c => new { IDMAPA = _CodNovoMapa, IDCPAGAR = c.ID });
                    connection.Execute(qryrel, parametros);

                    //################################################################*/


                    var totais = new Mapa1TotaisDTO();
                    var CalcReceitaTotal = auxCalculo.TotalNotasEmitidas;
                    var BaseImpostosLiq = auxCalculoMapa.CentrosCustoNotasEmitidasLiq;

                    var totContasPagar = lstContasPagar.Sum(x => Convert.ToDecimal(x.VBRUTO, CultureInfo.InvariantCulture));

                    totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "4.1",
                        IMPOSTO = "0",
                        PARTIC = (totContasPagar / CalcReceitaTotal) * 100,
                        TOTAIS = totContasPagar
                    };

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    var totaisCustoTotCCusto = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                        {
                            var repasseBloqueio = BaseImpostosLiq.FirstOrDefault(x => x.CODNUCLEO == "13") ?? new Mapa1CentroCustoDTO();
                            var vrat = decimal.Round(((totContasPagar / (auxCalculoMapa.TotalReceitaBruta - repasseBloqueio.VALOR)) * bimp.VALOR),14);
                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = "4.1",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = totContasPagar <= 0 ? 0 : decimal.Round((vrat * 100) / totContasPagar, 14),
                                VALOR = vrat,
                            };

                            totaisCustoTotCCusto.Add(calculo);
                        }
                    }


                    //forma antiga de calculo das despesas por nucleo usando porcentagem.
                    /*foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                        {
                            var vrat = decimal.Round(totContasPagar * (bimp.PORCENT / 100), 14);
                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = "4.1",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = totContasPagar <= 0 ? 0 : decimal.Round((vrat * 100) / totContasPagar, 14),
                                VALOR = vrat,
                            };

                            totaisCustoTotCCusto.Add(calculo);
                        }
                    }*/

                    res = connection.Execute(auxCalculoMapa.insertCcusto, totaisCustoTotCCusto);



                    // ****************** OUTRAS RECEITAS ***********************

                    decimal totOutrasReceitas = 0;

                    var lstOutrasReceitasCC = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var receita = auxCalculoMapa.OutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "4" || x.CGERENCIAL.StartsWith("4."))).ToList();
                        if (receita.Count() > 0)
                        {
                            foreach (var rec in receita)
                            {
                                totais = new Mapa1TotaisDTO
                                {
                                    CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                    CGERENCIAL = rec.CGERENCIAL,
                                    TOTAIS = Decimal.Round(Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture), 14),
                                };

                                var rot = connection.Execute(auxCalculoMapa.insertTotais, totais);

                                var otrCC = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                    CGERENCIAL = rec.CGERENCIAL,
                                    CODNUCLEO = rec.CODNUCLEO,
                                    NUCLEO = rec.NUCLEO ?? "SEM DESCRIÇÃO",
                                    VALOR = Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture),
                                    PORCENT = Convert.ToDecimal(rec.PORCENT)
                                    //Registros = g.ToList() // Lista de registros do grupo
                                };

                                rot = connection.Execute(auxCalculoMapa.insertCcusto, otrCC);

                                lstOutrasReceitasCC.Add(otrCC);
                            }

                            for (var i = 0; i < receita.Count(); i++)
                            {
                                totOutrasReceitas += Convert.ToDecimal(receita[i].VALOR);
                            }
                        }
                    }

                    //*********************



                    totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "4",
                        IMPOSTO = "0",
                        PARTIC = (totContasPagar / CalcReceitaTotal) * 100,
                        TOTAIS = totContasPagar + totOutrasReceitas
                    };

                    totaisCustoTotCCusto = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                        {
                            var repasseBloqueio = BaseImpostosLiq.FirstOrDefault(x => x.CODNUCLEO == "13") ?? new Mapa1CentroCustoDTO();
                            decimal otr = 0;
                            var otreceita = lstOutrasReceitasCC.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "4" || x.CGERENCIAL.StartsWith("4."))).ToList();

                            if (otreceita.Count() > 0)
                            {
                                otr = otreceita.Sum(x => x.VALOR);
                            }

                            var vrat = decimal.Round(((totContasPagar / (auxCalculoMapa.TotalReceitaBruta - repasseBloqueio.VALOR)) * bimp.VALOR), 14);
                            vrat = vrat + otr;

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = "4",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = totContasPagar <= 0 ? 0 : decimal.Round((vrat * 100) / totContasPagar, 14),
                                VALOR = vrat,
                            };

                            totaisCustoTotCCusto.Add(calculo);
                        }
                    }

                    res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, totaisCustoTotCCusto);

                    auxCalculoMapa.TotalContasPagar = totContasPagar + totOutrasReceitas; 
                    auxCalculoMapa.TotalContasPagarCentrosCusto = totaisCustoTotCCusto;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularResultadoLiquido(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var totContasPagar = auxCalculoMapa.TotalContasPagar;
                    var totReceitaLiquida = auxCalculoMapa.TotalReceitaLiquida;
                    var totResLiquido = totReceitaLiquida - totContasPagar - auxCalculoMapa.RepasseLiquido;
                    var totaisRecLiqCCusto = auxCalculoMapa.CentrosCustoReceitaLiquida;
                    var totaisCustoTotCCusto = auxCalculoMapa.TotalContasPagarCentrosCusto;

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "5",
                        TOTAIS = totResLiquido
                    };

                    var totaisResLiqCCusto = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var recLiq = totaisRecLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                        var custo = totaisCustoTotCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "5",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = decimal.Round((decimal.Round((recLiq - custo), 2) * 100) / totResLiquido, 2),
                            VALOR = recLiq - custo,
                        };

                        totaisResLiqCCusto.Add(calculo);

                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, totaisResLiqCCusto);

                    auxCalculoMapa.TotalResultadoLiquido = totResLiquido;
                    auxCalculoMapa.CentrosCustoResultadoLiquido = totaisResLiqCCusto;


                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = totaisRecLiqCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }


        //destaca os 13,30% de 11/06/2026 do resultado liquido
        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularFundoReservaGestaoAluguel(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {

                    var totais = new Mapa1TotaisDTO();

                    
                    decimal totFundoCusteio = 0;

                    var totResLiquido = auxCalculoMapa.TotalResultadoLiquido;

                    var totaisResLiqCCusto = auxCalculoMapa.CentrosCustoResultadoLiquido;

                    var ImpostosAliquotas = auxCalculoMapa.lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == false && x.FUNDO == true).ToList();
                    decimal aliquota = 0;
                    foreach (var imp in ImpostosAliquotas)
                    {
                        aliquota += (Convert.ToDecimal(imp.ALIQUOTA, CultureInfo.InvariantCulture) / 100);
                    }
                    if (aliquota == 0)
                        aliquota = 1;

                    //destaca os 13,30% de 11/06/2026
                    totFundoCusteio = totResLiquido * aliquota;



                    totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "7",
                        TOTAIS = totFundoCusteio,
                        PARTIC = (aliquota*100)
                    };

                    var totFundosReservaCCusto = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var resLiqNucleo = totaisResLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "7",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = decimal.Round((decimal.Round((resLiqNucleo * aliquota), 2) * 100) / totFundoCusteio, 2),
                            VALOR = (resLiqNucleo * aliquota),
                        };

                        totFundosReservaCCusto.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);
                    res = connection.Execute(auxCalculoMapa.insertCcusto, totFundosReservaCCusto);

                    auxCalculoMapa.TotalDistribuir = totResLiquido - totFundoCusteio;
                    auxCalculoMapa.TotalFundoReservaGestaoAluguel = totFundoCusteio;
                    auxCalculoMapa.CentrosCustoFundoReservaGestaoAluguel = totFundosReservaCCusto;


                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = totFundosReservaCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }


        //distribui valor destacado do resultado liquido entre socios de gestao
        private ResponseDtoWithData<Mapa1DistCCDTO> CalcularDistribuicaoSociosFundoGestaoAluguel(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    //13,30% do resultado liquido
                    //var totFundoGestaoAluguel = auxCalculoMapa.TotalFundoReservaGestaoAluguel; 
                    var totFundoGestaoAluguel = auxCalculoMapa.TotalResultadoLiquido;

                    var lstDistSociosFundoGestaoAluguel = Helper.DLookup<ParticipacaoViewDTO>(
                        @"select 
                        CSOCIOS.CODSOCIO,
                        CSOCIOS.NOME,
                        CSOCIOSPARTICIPACAO.CODPART,
                        CSOCIOSPARTICIPACAO.PORCENTAGEM,
                        CGRUPOS.CODGRUPO,
                        CGRUPOS.GRUPO,
                        CNUCLEOS.CODNUCLEO,
                        CNUCLEOS.NUCLEO
                        from CSOCIOS
                        inner join CSOCIOSPARTICIPACAO on 
                        CSOCIOSPARTICIPACAO.CODSOCIO = CSOCIOS.CODSOCIO
                        inner join CGRUPOS on
                        CGRUPOS.CODGRUPO = CSOCIOSPARTICIPACAO.CODGRUPO
                        inner join CNUCLEOS on
                        CNUCLEOS.CODNUCLEO = CSOCIOSPARTICIPACAO.CODNUCLEO
                        where CSOCIOSPARTICIPACAO.CODGRUPO = 9 and CSOCIOS.ATIVO = 1 
                        order by CSOCIOS.CODSOCIO;");

                    var insertDistSocios = @"INSERT INTO MAPA1DIST 
                        (CODMAPA1, CODSOCIO,CODGRUPO,PORCENTAGEM, TOTAIS)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODGRUPO, @PORCENTAGEM, @TOTAIS);";

                    var insertDistCC = @"INSERT INTO MAPA1DISTCCUSTO 
                        (CODMAPA1, CODSOCIO,CODNUCLEO,NUCLEO,PORCENT, VALOR)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODNUCLEO,@NUCLEO, @PORCENT, @VALOR);";

                    var Dist = new List<Mapa1DistDTO>();
                    var DistCCusto = new List<Mapa1DistCCDTO>();



                    foreach (var socios in lstDistSociosFundoGestaoAluguel)
                    {
                        var dist = new Mapa1DistDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CODSOCIO = socios.CODSOCIO,
                            CODGRUPO = socios.CODGRUPO,
                            PORCENTAGEM = socios.PORCENTAGEM,
                            TOTAIS = (totFundoGestaoAluguel * (socios.PORCENTAGEM / 100))
                        };

                        Dist.Add(dist);

                        foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                        {

                            var calculo = new Mapa1DistCCDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CODSOCIO = socios.CODSOCIO,
                                CODNUCLEO = Convert.ToInt16(centros.CODNUCLEO),
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = 0,
                                VALOR = 0,
                            };

                            DistCCusto.Add(calculo);

                        }
                    }

                    var res = connection.Execute(insertDistSocios, Dist);
                    res = connection.Execute(insertDistCC, DistCCusto);

                    return new ResponseDtoWithData<Mapa1DistCCDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = DistCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1DistCCDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1DistCCDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularFundoCusteioDespesasExtra(AuxCalculoMapaDTO auxCalculoMapa)
        {
            
            var lstFundoCusteio = Helper.DLookup<FundosReservaDTO>("CFUNDOSRESERVA",$"ATIVO = 1");

            var totFundosResCCusto = new List<Mapa1CentroCustoDTO>();

            if (lstFundoCusteio.Count > 0)
            {
                using var connection = _context.CreateConnection();
                {
                    try
                    {
                        decimal porcent = 0;

                        foreach (var fundo in lstFundoCusteio)
                        {
                            porcent += Convert.ToDecimal(fundo.PORCENT, CultureInfo.InvariantCulture);
                        }

                        var totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "8",
                            TOTAIS = auxCalculoMapa.TotalDistribuir * (porcent / 100),
                            PARTIC = porcent
                        };

                        foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                        {
                            var resLiq = auxCalculoMapa.CentrosCustoResultadoLiquido.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                            var custo = auxCalculoMapa.CentrosCustoFundoReservaGestaoAluguel.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                            var val = (resLiq - custo) * (porcent / 100);

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CGERENCIAL = "8",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round((decimal.Round(val, 2) * 100) / totais.TOTAIS, 2),
                                VALOR = val,
                            };

                            totFundosResCCusto.Add(calculo);

                        }

                        var res = connection.Execute(auxCalculoMapa.insertTotais, totais);
                        res = connection.Execute(auxCalculoMapa.insertCcusto, totFundosResCCusto);

                        auxCalculoMapa.TotalDistribuir = auxCalculoMapa.TotalDistribuir - totais.TOTAIS;
                        auxCalculoMapa.CentrosCustoFundoCusteioDespesasExtra = totFundosResCCusto;

                        return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                        {
                            IsOk = true,
                            Error = "",
                            Data = totFundosResCCusto
                        };
                    }
                    catch (SqlException e)
                    {
                        return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                        {
                            IsOk = false,
                            Error = $"{e.Message}",
                            Data = new List<Mapa1CentroCustoDTO>()
                        };
                    }
                }
            }

            return new ResponseDtoWithData<Mapa1CentroCustoDTO>
            {
                IsOk = true,
                Data = new List<Mapa1CentroCustoDTO>()
            };

        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularResultadoLiquidoaDistribuir(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    //destacado do resultado liquido os 13,30% fundo de reserva de gestão de aluguel,
                    //o que sobra é o total a distribuir para os sócios, baseado no resultado líquido dos núcleos

                    var TotalDistribuir = auxCalculoMapa.TotalDistribuir;

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "9",
                        PARTIC = 100,
                        TOTAIS = TotalDistribuir
                    };

                    var CentrosCustoResultadoLiquidoDistribuir = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var resLiq = auxCalculoMapa.CentrosCustoResultadoLiquido
                            .Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                        var fundo33 = auxCalculoMapa.CentrosCustoFundoReservaGestaoAluguel
                            .Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                        var fundoCusteio = auxCalculoMapa.CentrosCustoFundoCusteioDespesasExtra.Count() == 0 ? 0 
                            : auxCalculoMapa.CentrosCustoFundoCusteioDespesasExtra
                            .Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                        var val = (resLiq - fundo33 - fundoCusteio);

                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "9",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = decimal.Round((decimal.Round(val, 2) * 100) / totais.TOTAIS, 2),
                            VALOR = val,
                        };

                        CentrosCustoResultadoLiquidoDistribuir.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, CentrosCustoResultadoLiquidoDistribuir);

                    auxCalculoMapa.CentrosCustoResultadoLiquidoDistribuir = CentrosCustoResultadoLiquidoDistribuir;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CentrosCustoResultadoLiquidoDistribuir
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularTotalDistribuirFundoComum(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    decimal aliquotaFundoComum = 30;

                    var TotalDistribuirFundoComum = auxCalculoMapa.TotalDistribuir * (aliquotaFundoComum / 100);

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "10",
                        PARTIC = aliquotaFundoComum,
                        TOTAIS = TotalDistribuirFundoComum
                    };

                    var CalcularTotalDistribuirFundoComum = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var resDistFc = auxCalculoMapa.CentrosCustoResultadoLiquidoDistribuir
                            .Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                      
                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "10",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = 30,
                            VALOR = resDistFc * (aliquotaFundoComum / 100),
                        };

                        CalcularTotalDistribuirFundoComum.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, CalcularTotalDistribuirFundoComum);

                    auxCalculoMapa.TotalDistribuirFundoComum = TotalDistribuirFundoComum;
                    auxCalculoMapa.CentrosCustoTotalDistribuirFundoComum = CalcularTotalDistribuirFundoComum;

                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CalcularTotalDistribuirFundoComum
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1CentroCustoDTO> CalcularTotalDistribuirNucleos(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    decimal aliquotaNucleos = 70;

                    var TotalDistribuirNucleos = auxCalculoMapa.TotalDistribuir * (aliquotaNucleos / 100);

                    var totais = new Mapa1TotaisDTO
                    {
                        CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                        CGERENCIAL = "11",
                        PARTIC = aliquotaNucleos,
                        TOTAIS = TotalDistribuirNucleos
                    };

                    var CalcularTotalDistribuirNucleos = new List<Mapa1CentroCustoDTO>();

                    foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                    {
                        var resDistNucleos = auxCalculoMapa.CentrosCustoResultadoLiquidoDistribuir
                            .Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;


                        var calculo = new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CGERENCIAL = "11",
                            CODNUCLEO = centros.CODNUCLEO,
                            NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                            PORCENT = aliquotaNucleos,
                            VALOR = resDistNucleos * (aliquotaNucleos / 100),
                        };

                        CalcularTotalDistribuirNucleos.Add(calculo);
                    }

                    var res = connection.Execute(auxCalculoMapa.insertTotais, totais);

                    res = connection.Execute(auxCalculoMapa.insertCcusto, CalcularTotalDistribuirNucleos);

                    auxCalculoMapa.TotalDistribuirNucleos = TotalDistribuirNucleos;
                    auxCalculoMapa.CentrosCustoTotalDistribuirNucleos = CalcularTotalDistribuirNucleos;


                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = CalcularTotalDistribuirNucleos
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1CentroCustoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1CentroCustoDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa1DistCCDTO> CalcularDistribuicaoSociosFundoComum(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var TotalDistribuirFundoComum = auxCalculoMapa.TotalDistribuirFundoComum;

                    var lstDistSociosFundoComum = Helper.DLookup<ParticipacaoViewDTO>(
                        @"select 
                        CSOCIOS.CODSOCIO,
                        CSOCIOS.NOME,
                        CSOCIOSPARTICIPACAO.CODPART,
                        CSOCIOSPARTICIPACAO.STEP,
                        CSOCIOSPARTICIPACAO.PORCENTAGEM,
                        CGRUPOS.CODGRUPO,
                        CGRUPOS.GRUPO,
                        CNUCLEOS.CODNUCLEO,
                        CNUCLEOS.NUCLEO
                        from CSOCIOS
                        inner join CSOCIOSPARTICIPACAO on 
                        CSOCIOSPARTICIPACAO.CODSOCIO = CSOCIOS.CODSOCIO
                        inner join CGRUPOS on
                        CGRUPOS.CODGRUPO = CSOCIOSPARTICIPACAO.CODGRUPO
                        inner join CNUCLEOS on
                        CNUCLEOS.CODNUCLEO = CSOCIOSPARTICIPACAO.CODNUCLEO
                        where CSOCIOSPARTICIPACAO.CODGRUPO = 10 and CSOCIOS.ATIVO = 1 
                        order by CSOCIOS.CODSOCIO;");

                    var insertDistSocios = @"INSERT INTO MAPA1DIST 
                        (CODMAPA1, CODSOCIO,CODGRUPO,PORCENTAGEM, TOTAIS)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODGRUPO, @PORCENTAGEM, @TOTAIS);";

                    var insertDistCC = @"INSERT INTO MAPA1DISTCCUSTO 
                        (CODMAPA1, CODSOCIO,CODNUCLEO,NUCLEO,STEP,PORCENT, VALOR)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODNUCLEO,@NUCLEO, @STEP,@PORCENT, @VALOR);";

                    var Dist = new List<Mapa1DistDTO>();
                    var DistCCusto = new List<Mapa1DistCCDTO>();



                    foreach (var socios in lstDistSociosFundoComum)
                    {
                        var dist = new Mapa1DistDTO
                        {
                            CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                            CODSOCIO = socios.CODSOCIO,
                            CODGRUPO = socios.CODGRUPO,
                            PORCENTAGEM = socios.PORCENTAGEM,
                            TOTAIS = (TotalDistribuirFundoComum * (socios.PORCENTAGEM / 100))
                        };

                        Dist.Add(dist);

                        foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                        {
                            var resDistSocio = auxCalculoMapa.CentrosCustoTotalDistribuirFundoComum.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                            var calculo = new Mapa1DistCCDTO
                            {
                                CODMAPA1 = auxCalculoMapa.CodNovoMapa,
                                CODSOCIO = socios.CODSOCIO,
                                CODNUCLEO = Convert.ToInt16(centros.CODNUCLEO),
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                STEP = socios.STEP,
                                PORCENT = socios.PORCENTAGEM,
                                VALOR = (resDistSocio * (socios.PORCENTAGEM / 100)),
                            };

                            DistCCusto.Add(calculo);
                        }
                    }

                    var res = connection.Execute(insertDistSocios, Dist);
                    res = connection.Execute(insertDistCC, DistCCusto);

                    return new ResponseDtoWithData<Mapa1DistCCDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = DistCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa1DistCCDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa1DistCCDTO>()
                    };
                }
            }
        }

        private ResponseDtoWithData<Mapa2DistCCDTO> CalcularDistribuicaoSociosNucleos(AuxCalculoMapaDTO auxCalculoMapa)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    decimal total = 0;
                    var TotalDistribuirNucleos = auxCalculoMapa.TotalDistribuirNucleos;

                    var lstDistSociosNucleos = Helper.DLookup<ParticipacaoViewDTO>(
                        @"select 
                        CSOCIOS.CODSOCIO,
                        CSOCIOS.NOME,
                        CSOCIOSPARTICIPACAO.CODPART,
                        CSOCIOSPARTICIPACAO.STEP,
                        CSOCIOSPARTICIPACAO.PORCENTAGEM,
                        CGRUPOS.CODGRUPO,
                        CGRUPOS.GRUPO,
                        CNUCLEOS.CODNUCLEO,
                        CNUCLEOS.NUCLEO
                        from CSOCIOS
                        inner join CSOCIOSPARTICIPACAO on 
                        CSOCIOSPARTICIPACAO.CODSOCIO = CSOCIOS.CODSOCIO
                        inner join CGRUPOS on
                        CGRUPOS.CODGRUPO = CSOCIOSPARTICIPACAO.CODGRUPO
                        inner join CNUCLEOS on
                        CNUCLEOS.CODNUCLEO = CSOCIOSPARTICIPACAO.CODNUCLEO
                        where CSOCIOSPARTICIPACAO.CODGRUPO = 11 and CSOCIOS.ATIVO = 1 
                        order by CSOCIOS.CODSOCIO;");

                    var insertDistSocios = @"INSERT INTO MAPA2DIST 
                        (CODMAPA2, CODSOCIO,CODGRUPO,PORCENTAGEM, TOTAIS)
                        VALUES 
                        (@CODMAPA2, @CODSOCIO, @CODGRUPO, @PORCENTAGEM, @TOTAIS);";

                    var insertDistCC = @"INSERT INTO MAPA2DISTCCUSTO 
                        (CODMAPA2, CODSOCIO,CODNUCLEO,NUCLEO,STEP,PORCENT, VALOR)
                        VALUES 
                        (@CODMAPA2, @CODSOCIO, @CODNUCLEO,@NUCLEO,@STEP, @PORCENT, @VALOR);";


                    var DistSociosNucleos = new List<Mapa2DistDTO>();
                    var DistSociosNucleosCCusto = new List<Mapa2DistCCDTO>();
                    var calculo = new Mapa2DistCCDTO();

                    var lstSociosGroup = lstDistSociosNucleos
                    .GroupBy(item => new { item.CODSOCIO, item.CODGRUPO, item.NOME })
                    .OrderBy(grupo => grupo.Key.CODSOCIO)
                    .Select(grupo => new {
                        CODSOCIO = grupo.Key.CODSOCIO,
                        CODGRUPO = grupo.Key.CODGRUPO,
                        NOME = grupo.Key.NOME,
                        PORCENTAGEM = grupo.Sum(item => item.PORCENTAGEM)
                    }).ToList();


                    foreach (var socios in lstSociosGroup)
                    {
                        foreach (var centros in auxCalculoMapa.CentrosCusto.Where(x => x.CODNUCLEO != "13"))
                        {
                            var SocioNucleo = lstDistSociosNucleos
                                        .Where(x => x.CODSOCIO == socios.CODSOCIO &&
                                        x.CODNUCLEO == Convert.ToInt16(centros.CODNUCLEO)).FirstOrDefault();

                            if(SocioNucleo != null)
                            {
                                var TotalDistribuirNucleo = auxCalculoMapa.CentrosCustoTotalDistribuirNucleos.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault();

                                calculo = new Mapa2DistCCDTO
                                {
                                    CODMAPA2 = auxCalculoMapa.CodNovoMapa,
                                    CODSOCIO = socios.CODSOCIO,
                                    CODNUCLEO = Convert.ToInt16(SocioNucleo.CODNUCLEO),
                                    NUCLEO = SocioNucleo.NUCLEO ?? "SEM DESCRIÇÃO",
                                    STEP = SocioNucleo.STEP,
                                    PORCENT = SocioNucleo.PORCENTAGEM,
                                    VALOR = ((TotalDistribuirNucleo == null ? 0 : TotalDistribuirNucleo.VALOR) * (SocioNucleo.PORCENTAGEM / 100)),
                                };

                                total += ((TotalDistribuirNucleo == null ? 0 : TotalDistribuirNucleo.VALOR) * (SocioNucleo.PORCENTAGEM / 100));
                            }
                            else
                            {
                                calculo = new Mapa2DistCCDTO
                                {
                                    CODMAPA2 = auxCalculoMapa.CodNovoMapa,
                                    CODSOCIO = socios.CODSOCIO,
                                    CODNUCLEO = Convert.ToInt16(centros.CODNUCLEO),
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    STEP = 0,
                                    PORCENT = 0,
                                    VALOR = 0,
                                };
                            }

                            DistSociosNucleosCCusto.Add(calculo);

                        }

                        var dist = new Mapa2DistDTO
                        {
                            CODMAPA2 = auxCalculoMapa.CodNovoMapa,
                            CODSOCIO = socios.CODSOCIO,
                            CODGRUPO = socios.CODGRUPO,
                            PORCENTAGEM = 0,
                            TOTAIS = total
                        };

                        total = 0;

                        DistSociosNucleos.Add(dist);

                    }

                    var res = connection.Execute(insertDistSocios, DistSociosNucleos);
                    res = connection.Execute(insertDistCC, DistSociosNucleosCCusto);

                    return new ResponseDtoWithData<Mapa2DistCCDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = DistSociosNucleosCCusto
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<Mapa2DistCCDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<Mapa2DistCCDTO>()
                    };
                }
            }
        }




        //################### FUNÇÕES LEGADAS ########################

        public ResponseDto CadastrarMapa1Legado(Mapa1DTO Mapa1)
        {
            bool ok = true;
            //string erro = "";
            var totais = new Mapa1TotaisDTO();

            using var connection = _context.CreateLegadoConnection();
            {
                try
                {

                    var fechados = Helper.DLookupLegado<Mapa1DTO>("MAPA1",
                        $"DTINICIAL >= '{Mapa1.DTINICIAL}' and " +
                        $"DTFINAL < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}'");

                    foreach (var x in fechados)
                    {
                        if (x.FECHADO)
                        {
                            return new ResponseDto
                            {
                                IsOk = false,
                                Error = "Não Foi Possível Gerar o Mapa, Este Período Já Está Fechado."
                            };
                        }
                    }

                    var query = "insert into MAPA1 " +
                        "(DTINICIAL,DTFINAL,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@DTINICIAL,@DTFINAL,@CODUSUARIOCAD,@DTCRIACAO); " +
                        "SELECT SCOPE_IDENTITY() AS CODIGO;";

                    string insertTotais = @"INSERT INTO MAPA1TOTAIS 
                        (CODMAPA1, CGERENCIAL,PARTIC,TOTAIS, CODIMPOSTO, IMPOSTO)
                        VALUES 
                        (@CODMAPA1, @CGERENCIAL, @PARTIC, @TOTAIS, @CODIMPOSTO, @IMPOSTO);";

                    string insertQuery = @"INSERT INTO MAPA1CCUSTO 
                        (CODMAPA1, CGERENCIAL, CODNUCLEO, NUCLEO, VALOR, PORCENT, CODIMPOSTO, IMPOSTO)
                        VALUES 
                        (@CODMAPA1, @CGERENCIAL, @CODNUCLEO, @NUCLEO, @VALOR, @PORCENT, @CODIMPOSTO, @IMPOSTO);";

                    var mapa = new
                    {
                        DTINICIAL = Mapa1.DTINICIAL,
                        DTFINAL = Mapa1.DTFINAL,
                        CODUSUARIOCAD = Mapa1.CODUSUARIOCAD,
                        DTCRIACAO = DateTime.Now,
                    };


                    int CodNovoMapa = connection.QuerySingle<int>(query, mapa);
                    _CodNovoMapa = CodNovoMapa;

                    var lstImpostos = connection.Query<ImpostosDTO>(auxCalculo.queryImpostos);

                    var contas = Helper.DLookup<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                        $"EMISSAONF >= '{Mapa1.DTINICIAL}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}' and " +
                        $"not EMISSAONF is null");

                    if (contas.Count() > 0)
                    {
                        var lstContasReceber = contas;

                        var CentrosCusto = lstContasReceber.Where(x => x.CENTROCUSTO != "13").OrderBy(x => x.CENTROCUSTO).GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new
                        {
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                        })
                        .ToList();

                        //############## CALCULO RECEITA BRUTA ################



                        //################# NOTAS EMITIDAS E BAIXADAS NO MES DE COMPETENCIA #################

                        var lstReceitaTotal = lstContasReceber;

                        var CalcReceitaTotal = lstReceitaTotal.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                        var CalcReceitaTotalsemRepasse = lstReceitaTotal.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                        var CentrosCustoReceitaTotal = lstReceitaTotal.Where(x => x.CENTROCUSTO != "13").GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.1",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaTotal, 14),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();



                        // ****************** CALCULO REPASSE ***********************

                        var CentrosCustoRepasse = lstReceitaTotal.Where(x => x.CENTROCUSTO == "13").GroupBy(x => x.CENTROCUSTO)
                       .Select(g => new Mapa1CentroCustoDTO
                       {
                           CODMAPA1 = CodNovoMapa,
                           CGERENCIAL = "1.4",
                           CODNUCLEO = "1",
                           NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                           VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                           PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaTotal, 14),
                           //Registros = g.ToList() // Lista de registros do grupo
                       }).OrderBy(y => y.CODNUCLEO)
                       .ToList();

                        decimal VRepasse = 0;
                        decimal tribret = 0;
                        var itemEspecifico = CentrosCustoReceitaTotal.FirstOrDefault(c => c.CODNUCLEO == "1");
                        if (itemEspecifico != null && CentrosCustoRepasse.Count() > 0)
                        {
                            foreach (var item in CentrosCustoRepasse)
                            {
                                itemEspecifico.VALOR += item.VALOR;
                                itemEspecifico.PORCENT += item.PORCENT;
                            }

                            VRepasse = CentrosCustoRepasse.Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "1.4",
                                TOTAIS = VRepasse
                            };

                            var rep = connection.Execute(insertTotais, totais);

                            var repasseCC = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "1.4",
                                CODNUCLEO = itemEspecifico.CODNUCLEO,
                                NUCLEO = itemEspecifico.NUCLEO ?? "SEM DESCRIÇÃO",
                                VALOR = VRepasse,
                                PORCENT = 0,
                                //Registros = g.ToList() // Lista de registros do grupo
                            };

                            rep = connection.Execute(insertQuery, repasseCC);

                            var RepasseAliquotas = lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == true);
                            var totAliq = RepasseAliquotas.Sum(x => Convert.ToDecimal(x.ALIQUOTA, CultureInfo.InvariantCulture));

                            tribret = VRepasse * (totAliq / 100);
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "1.5",
                                TOTAIS = tribret
                            };

                            rep = connection.Execute(insertTotais, totais);

                            repasseCC = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "1.5",
                                CODNUCLEO = itemEspecifico.CODNUCLEO,
                                NUCLEO = itemEspecifico.NUCLEO ?? "SEM DESCRIÇÃO",
                                VALOR = tribret,
                                PORCENT = 0,
                                //Registros = g.ToList() // Lista de registros do grupo
                            };

                            rep = connection.Execute(insertQuery, repasseCC);

                        }
                        // ****************** CALCULO REPASSE ***********************


                        // ****************** OUTRAS RECEITAS ***********************
                        decimal totOutrasReceitas = 0;

                        List<OutrasReceitasDTO> lstOutrasReceitas = new();

                        var OutrasReceitas = _IOutrasReceitas.GetAllOutrasReceitasLegado(Mapa1.DTINICIAL, Mapa1.DTFINAL);

                        if (OutrasReceitas != null && OutrasReceitas.IsOk && OutrasReceitas.Data.Count() > 0)
                        {
                            lstOutrasReceitas = OutrasReceitas.Data.ToList();

                            foreach (var centros in CentrosCusto)
                            {
                                var receita = lstOutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "1" || x.CGERENCIAL.StartsWith("1."))).ToList();

                                if (receita.Count() > 0)
                                {
                                    foreach (var rec in receita)
                                    {
                                        totais = new Mapa1TotaisDTO
                                        {
                                            CODMAPA1 = CodNovoMapa,
                                            CGERENCIAL = rec.CGERENCIAL,
                                            TOTAIS = Decimal.Round(Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture), 14),
                                        };

                                        var rot = connection.Execute(insertTotais, totais);

                                        var otrCC = new Mapa1CentroCustoDTO
                                        {
                                            CODMAPA1 = CodNovoMapa,
                                            CGERENCIAL = rec.CGERENCIAL,
                                            CODNUCLEO = rec.CODNUCLEO,
                                            NUCLEO = rec.NUCLEO ?? "SEM DESCRIÇÃO",
                                            VALOR = Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture),
                                            PORCENT = Convert.ToDecimal(rec.PORCENT)
                                            //Registros = g.ToList() // Lista de registros do grupo
                                        };

                                        rot = connection.Execute(insertQuery, otrCC);
                                    }

                                    for (var i = 0; i < receita.Count(); i++)
                                    {
                                        totOutrasReceitas += Convert.ToDecimal(receita[i].VALOR);
                                    }
                                }
                            }
                        }


                        // ****************** OUTRAS RECEITAS ***********************

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1",
                            TOTAIS = 0 //CalcReceitaTotal
                        };

                        var res = connection.Execute(insertTotais, totais);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.1",
                            TOTAIS = CalcReceitaTotal
                        };

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, CentrosCustoReceitaTotal);

                        //###################################################################################



                        //################# NOTAS EMITIDAS NO MES MAS NÃO BAIXADAS ##########################

                        var lstReceitaBloqueada = Helper.DLookupLegado<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                        $"(EMISSAONF >= '{Mapa1.DTINICIAL}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') and " +
                        $"not EMISSAONF is null and " +
                        $"(DTBAIXA IS NULL OR DTBAIXA > '{Mapa1.DTFINAL}') ;");

                        var CalcReceitaBloqueada = lstReceitaBloqueada.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                        var CentrosCustoReceitaBloqueada = lstReceitaBloqueada.Where(x => x.CENTROCUSTO != "13").GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.2",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaBloqueada, 14),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.2",
                            TOTAIS = CalcReceitaBloqueada
                        };

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, CentrosCustoReceitaBloqueada);

                        //###################################################################################



                        //############## NOTAS EMITIDAS ANTES DO MES BAIXADAS NA COMPETENCIA ################

                        var lstReceitaLiberada = Helper.DLookupLegado<CReceberDTO>("HCRECEBER",
                            $"DELETED = 0 and CANCELADO = 'NÃO' and EXCLUIRCALCULO = 0 AND " +
                            $"(DTBAIXA >= '{Mapa1.DTINICIAL}' AND DTBAIXA < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $"AND EMISSAONF < '{Mapa1.DTINICIAL}' and " +
                            $"not EMISSAONF is null" +
                            $"");

                        var CalcReceitaLiberada = lstReceitaLiberada.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                        var CentrosCustoReceitaLiberada = lstReceitaLiberada.Where(x => x.CENTROCUSTO != "13").GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.3",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaLiberada, 14),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.3",
                            TOTAIS = CalcReceitaLiberada
                        };

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, CentrosCustoReceitaLiberada);

                        //###################################################################################



                        //############## CALCULO BASE IMPOSTOS COM REPASSE ##############################################

                        var TotalBaseCalcImpostos = (CalcReceitaTotal + CalcReceitaLiberada - CalcReceitaBloqueada);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "2.1",
                            TOTAIS = TotalBaseCalcImpostos
                        };

                        res = connection.Execute(insertTotais, totais);

                        var BaseImpostos = new List<Mapa1CentroCustoDTO>();
                        decimal soma = 0;
                        foreach (var centros in CentrosCusto)
                        {

                            var ReceitaTotal = CentrosCustoReceitaTotal.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                            var ReceitaBloqueada = CentrosCustoReceitaBloqueada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                            var ReceitaLiberada = CentrosCustoReceitaLiberada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                            var valor = (ReceitaTotal + ReceitaLiberada) - ReceitaBloqueada;
                            var porcent = Decimal.Round((valor / TotalBaseCalcImpostos) * 100, 14);

                            //if (lstOutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList().Count() > 0)
                            //{
                            //    valor += totOutrasReceitas;
                            //}

                            soma += valor;

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "2.1",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                VALOR = valor,
                                PORCENT = porcent
                            };

                            BaseImpostos.Add(calculo);
                        }

                        res = connection.Execute(insertQuery, BaseImpostos);

                        //###################################################################################


                        //############## CALCULO BASE IMPOSTOS SEM REPASSE ##############################################

                        var TotalBaseCalcImpostosLiq = (CalcReceitaTotal + CalcReceitaLiberada + totOutrasReceitas + tribret - CalcReceitaBloqueada - VRepasse);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "2",
                            TOTAIS = TotalBaseCalcImpostosLiq
                        };

                        res = connection.Execute(insertTotais, totais);

                        var BaseImpostosLiq = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {

                            var ReceitaTotal = CentrosCustoReceitaTotal.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                            var ReceitaBloqueada = CentrosCustoReceitaBloqueada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                            var ReceitaLiberada = CentrosCustoReceitaLiberada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                            decimal vliqrepasse = 0;
                            decimal porcliqvrepasse = 0;
                            decimal vliqoutrec = 0;

                            foreach (var item in lstOutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "1" || x.CGERENCIAL.StartsWith("1."))))
                            {
                                vliqoutrec += Convert.ToDecimal(item.VALOR);
                            }

                            foreach (var item in CentrosCustoRepasse.Where(x => x.CODNUCLEO == centros.CODNUCLEO))
                            {
                                var RepasseAliquotas = lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == true);
                                var totAliq = RepasseAliquotas.Sum(x => Convert.ToDecimal(x.ALIQUOTA, CultureInfo.InvariantCulture));
                                vliqrepasse += item.VALOR;
                                porcliqvrepasse += totAliq;
                            }

                            porcliqvrepasse = vliqrepasse * (porcliqvrepasse / 100);

                            var valor = (ReceitaTotal + ReceitaLiberada + porcliqvrepasse + vliqoutrec) - ReceitaBloqueada - vliqrepasse;
                            var porcent = Decimal.Round((valor / TotalBaseCalcImpostosLiq) * 100, 14);

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "2",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                VALOR = valor,
                                PORCENT = porcent
                            };

                            BaseImpostosLiq.Add(calculo);
                        }

                        res = connection.Execute(insertQuery, BaseImpostosLiq);

                        //###################################################################################



                        //############## CALCULO IMPOSTOS CENTROS CUSTO #####################################

                        var totaisImpostos = new List<Mapa1TotaisDTO>();
                        var totaisImpostosCCusto = new List<Mapa1CentroCustoDTO>();

                        //************* CALCULO SOBRE BASE DE IMPOSTOS ***********************

                        var ImpostosAliquotas = lstImpostos.Where(x => x.RECEITAS == false && x.REPASSE == false);

                        foreach (var imp in ImpostosAliquotas)
                        {
                            var aliquota = (Convert.ToDecimal(imp.ALIQUOTA, CultureInfo.InvariantCulture) / 100);
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = imp.CGERENCIAL,
                                CODIMPOSTO = imp.CODIMPOSTO,
                                IMPOSTO = imp.DESCRICAO,
                                PARTIC = (aliquota * 100),
                                TOTAIS = decimal.Round(TotalBaseCalcImpostos * aliquota, 14)
                            };

                            totaisImpostos.Add(totais);
                        }

                        //********************************************************************

                        //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                        var lstReceitas = _IReceitasFinanceiras.GetAllRendimentosLegado(Mapa1.DTINICIAL, Mapa1.DTFINAL);

                        if (lstReceitas.Data.Count() > 0)
                        {
                            var totalReceitasFinanc = lstReceitas.Data.Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));

                            ImpostosAliquotas = lstImpostos.Where(x => x.RECEITAS == true).ToList();

                            foreach (var imp in ImpostosAliquotas)
                            {
                                var aliquota = (Convert.ToDecimal(imp.ALIQUOTA, CultureInfo.InvariantCulture) / 100);
                                totais = new Mapa1TotaisDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = imp.CGERENCIAL,
                                    CODIMPOSTO = imp.CODIMPOSTO,
                                    IMPOSTO = imp.DESCRICAO,
                                    PARTIC = (aliquota * 100),
                                    TOTAIS = decimal.Round(totalReceitasFinanc * aliquota, 14)
                                };

                                totaisImpostos.Add(totais);
                            }
                        }

                        //********************************************************************

                        //************* CALCULO PARA OS NUCLEOS ******************************

                        foreach (var centros in CentrosCusto)
                        {
                            foreach (var imp in totaisImpostos)
                            {
                                foreach (var bimp in BaseImpostos.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                                {
                                    var calculo = new Mapa1CentroCustoDTO
                                    {
                                        CODMAPA1 = CodNovoMapa,
                                        CGERENCIAL = imp.CGERENCIAL,
                                        CODIMPOSTO = imp.CODIMPOSTO,
                                        IMPOSTO = imp.IMPOSTO,
                                        CODNUCLEO = bimp.CODNUCLEO,
                                        NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                        VALOR = decimal.Round(imp.TOTAIS * (bimp.PORCENT / 100), 14),
                                        PORCENT = bimp.PORCENT
                                    };

                                    totaisImpostosCCusto.Add(calculo);
                                }
                            }
                        }

                        //********************************************************************

                        res = connection.Execute(insertTotais, totaisImpostos);

                        res = connection.Execute(insertQuery, totaisImpostosCCusto);

                        //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                        var totalizadorImpostos = new List<Mapa1TotaisDTO>();
                        var totalizadorImpostosCCusto = new List<Mapa1CentroCustoDTO>();

                        var cgerenciais = new Dictionary<int, string>
                            {
                                {1, "2.2"},
                                {2, "2.3"},
                                {3, "2.4"}
                            };

                        foreach (var cgr in cgerenciais)
                        {
                            var ti = totaisImpostos.Where(x => x.CGERENCIAL == cgr.Value).Sum(x => x.TOTAIS);
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = $"{cgr.Value}.1",
                                TOTAIS = ti,
                                PARTIC = decimal.Round(((ti * 100) / TotalBaseCalcImpostosLiq), 14)
                            };

                            totalizadorImpostos.Add(totais);

                            foreach (var bimp in CentrosCusto)
                            {
                                var somaImpostos = totaisImpostosCCusto.Where(x => x.CODNUCLEO == bimp.CODNUCLEO && x.CGERENCIAL == cgr.Value).Sum(x => x.VALOR);
                                var bi = BaseImpostosLiq.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = $"{cgr.Value}.1",
                                    CODNUCLEO = bimp.CODNUCLEO,
                                    NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = decimal.Round(((somaImpostos * 100) / bi), 14),
                                    VALOR = decimal.Round(somaImpostos, 14),
                                };

                                totalizadorImpostosCCusto.Add(calculo);
                            }
                        }

                        //************* CALCULO SOBRE RECEITAS FINANCEIRAS *******************

                        res = connection.Execute(insertTotais, totalizadorImpostos);

                        res = connection.Execute(insertQuery, totalizadorImpostosCCusto);

                        //###################################################################################



                        //############## CALCULO RECEITA LIQUIDA ############################################

                        var totaisRecLiqCCusto = new List<Mapa1CentroCustoDTO>();

                        //TotalBaseCalcImpostos = TotalBaseCalcImpostos + tribret - VRepasse;

                        var totReceitaLiquida = decimal.Round(TotalBaseCalcImpostosLiq, 14) - totaisImpostos.Sum(x => x.TOTAIS);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "3",
                            TOTAIS = totReceitaLiquida
                        };

                        foreach (var bimp in CentrosCusto)
                        {
                            var somaImpostos = totaisImpostosCCusto.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                            var totImpostosCCusto = BaseImpostosLiq.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "3",
                                CODNUCLEO = bimp.CODNUCLEO,
                                NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round((decimal.Round((totImpostosCCusto - somaImpostos), 2) * 100) / totReceitaLiquida, 2),
                                VALOR = decimal.Round((totImpostosCCusto - somaImpostos), 14),
                            };

                            totaisRecLiqCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisRecLiqCCusto);

                        //###################################################################################

                        //############## CALCULO CUSTO TOTAL ##############################################

                        var lstContasPagar = Helper.DLookupLegado<CPagarDTO>("HCPAGAR",
                            $"DELETED = 0 AND CANCELADO = 'NÃO' AND EXCLUIRCALCULO = 0 AND " +
                            $"(DTVENCIMENTO >= '{Mapa1.DTINICIAL}' AND DTVENCIMENTO < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $";");


                        //############## GERA RELAÇÃO ENTRE MAPA E CONTAS A PAGAR ################

                        var qryrel = "INSERT INTO RMAPACPAGAR (IDMAPA, IDCPAGAR) VALUES (@IDMAPA, @IDCPAGAR)";
                        var parametros = lstContasPagar.Select(c => new { IDMAPA = _CodNovoMapa, IDCPAGAR = c.ID });
                        connection.Execute(qryrel, parametros);

                        //################################################################

                        var totContasPagar = lstContasPagar.Sum(x => Convert.ToDecimal(x.VBRUTO, CultureInfo.InvariantCulture));

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "4.1",
                            IMPOSTO = "0",
                            PARTIC = (totContasPagar / CalcReceitaTotal) * 100,
                            TOTAIS = totContasPagar
                        };

                        res = connection.Execute(insertTotais, totais);

                        var totaisCustoTotCCusto = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                            {
                                var vrat = decimal.Round(totContasPagar * (bimp.PORCENT / 100), 14);
                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = "4.1",
                                    CODNUCLEO = centros.CODNUCLEO,
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = totContasPagar <= 0 ? 0 : decimal.Round((vrat * 100) / totContasPagar, 14),
                                    VALOR = vrat,
                                };

                                totaisCustoTotCCusto.Add(calculo);
                            }
                        }

                        res = connection.Execute(insertQuery, totaisCustoTotCCusto);



                        // ****************** OUTRAS RECEITAS ***********************

                        totOutrasReceitas = 0;

                        var lstOutrasReceitasCC = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            var receita = lstOutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "4" || x.CGERENCIAL.StartsWith("4."))).ToList();
                            if (receita.Count() > 0)
                            {
                                foreach (var rec in receita)
                                {
                                    totais = new Mapa1TotaisDTO
                                    {
                                        CODMAPA1 = CodNovoMapa,
                                        CGERENCIAL = rec.CGERENCIAL,
                                        TOTAIS = Decimal.Round(Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture), 14),
                                    };

                                    var rot = connection.Execute(insertTotais, totais);

                                    var otrCC = new Mapa1CentroCustoDTO
                                    {
                                        CODMAPA1 = CodNovoMapa,
                                        CGERENCIAL = rec.CGERENCIAL,
                                        CODNUCLEO = rec.CODNUCLEO,
                                        NUCLEO = rec.NUCLEO ?? "SEM DESCRIÇÃO",
                                        VALOR = Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture),
                                        PORCENT = Convert.ToDecimal(rec.PORCENT)
                                        //Registros = g.ToList() // Lista de registros do grupo
                                    };

                                    rot = connection.Execute(insertQuery, otrCC);

                                    lstOutrasReceitasCC.Add(otrCC);
                                }

                                for (var i = 0; i < receita.Count(); i++)
                                {
                                    totOutrasReceitas += Convert.ToDecimal(receita[i].VALOR);
                                }
                            }
                        }

                        //*********************

                        //totContasPagar = totContasPagar + totOutrasReceitas;

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "4",
                            IMPOSTO = "0",
                            PARTIC = (totContasPagar / CalcReceitaTotal) * 100,
                            TOTAIS = totContasPagar + totOutrasReceitas
                        };

                        totaisCustoTotCCusto = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                            {
                                decimal otr = 0;
                                var otreceita = lstOutrasReceitasCC.Where(x => x.CODNUCLEO == centros.CODNUCLEO && (x.CGERENCIAL == "4" || x.CGERENCIAL.StartsWith("4."))).ToList();

                                if (otreceita.Count() > 0)
                                {
                                    otr = otreceita.Sum(x => x.VALOR);
                                }

                                var vrat = decimal.Round(totContasPagar * (bimp.PORCENT / 100), 14);
                                vrat = vrat + otr;

                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = "4",
                                    CODNUCLEO = centros.CODNUCLEO,
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = totContasPagar <= 0 ? 0 : decimal.Round((vrat * 100) / totContasPagar, 14),
                                    VALOR = vrat,
                                };

                                totaisCustoTotCCusto.Add(calculo);
                            }
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisCustoTotCCusto);


                        //###################################################################################

                        //############## CALCULO RESULTADO LIQUIDO ##########################################

                        totContasPagar = totContasPagar + totOutrasReceitas;

                        var totResLiquido = totReceitaLiquida - totContasPagar;

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "5",
                            TOTAIS = totResLiquido
                        };

                        var totaisResLiqCCusto = new List<Mapa1CentroCustoDTO>();
                        foreach (var centros in CentrosCusto)
                        {
                            var recLiq = totaisRecLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                            var custo = totaisCustoTotCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "5",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round((decimal.Round((recLiq - custo), 2) * 100) / totResLiquido, 2),
                                VALOR = recLiq - custo,
                            };

                            totaisResLiqCCusto.Add(calculo);

                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisResLiqCCusto);
                        //###################################################################################

                        //############## DISTRIBUIÇÃO GRATIFICAÇÃO FUNDO 33% ##########################################

                        decimal perc = (decimal)33 / 100;

                        decimal totfundo33 = (totResLiquido * perc);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "7",
                            PARTIC = 33,
                            TOTAIS = totfundo33
                        };

                        var totfundo33CCusto = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            var resLiq = totaisResLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "7",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round((decimal.Round((resLiq * perc), 2) * 100) / totfundo33, 2),
                                VALOR = (resLiq * perc),
                            };

                            totfundo33CCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totfundo33CCusto);
                        //###################################################################################

                        //############## DISTRIBUIÇÃO SOCIOS ##########################################

                        var lstSocios = Helper.DLookupLegado<ParticipacaoViewDTO>(
                        @"select 
                        CSOCIOS.CODSOCIO,
                        CSOCIOS.NOME,
                        CSOCIOSPARTICIPACAO.CODPART,
                        CSOCIOSPARTICIPACAO.PORCENTAGEM,
                        CGRUPOS.CODGRUPO,
                        CGRUPOS.GRUPO,
                        CNUCLEOS.CODNUCLEO,
                        CNUCLEOS.NUCLEO
                        from CSOCIOS
                        inner join CSOCIOSPARTICIPACAO on 
                        CSOCIOSPARTICIPACAO.CODSOCIO = CSOCIOS.CODSOCIO
                        inner join CGRUPOS on
                        CGRUPOS.CODGRUPO = CSOCIOSPARTICIPACAO.CODGRUPO
                        inner join CNUCLEOS on
                        CNUCLEOS.CODNUCLEO = CSOCIOSPARTICIPACAO.CODNUCLEO
                        where CSOCIOSPARTICIPACAO.CODNUCLEO = 99 and CSOCIOS.ATIVO = 1 
                        order by CGRUPOS.CODGRUPO,CSOCIOS.NOME;");

                        var insertDistSocios = @"INSERT INTO MAPA1DIST 
                        (CODMAPA1, CODSOCIO,CODGRUPO,PORCENTAGEM, TOTAIS)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODGRUPO, @PORCENTAGEM, @TOTAIS);";

                        var insertDistCC = @"INSERT INTO MAPA1DISTCCUSTO 
                        (CODMAPA1, CODSOCIO,CODNUCLEO,NUCLEO,PORCENT, VALOR)
                        VALUES 
                        (@CODMAPA1, @CODSOCIO, @CODNUCLEO,@NUCLEO, @PORCENT, @VALOR);";

                        var totDist33 = new List<Mapa1DistDTO>();
                        var totDist33CCusto = new List<Mapa1DistCCDTO>();

                        foreach (var socios in lstSocios)
                        {
                            var dist = new Mapa1DistDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CODSOCIO = socios.CODSOCIO,
                                CODGRUPO = socios.CODGRUPO,
                                PORCENTAGEM = socios.PORCENTAGEM,
                                TOTAIS = totfundo33 * (socios.PORCENTAGEM / 100)
                            };

                            totDist33.Add(dist);

                            foreach (var centros in CentrosCusto)
                            {
                                var resDistSocio = totfundo33CCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                                var calculo = new Mapa1DistCCDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CODSOCIO = socios.CODSOCIO,
                                    CODNUCLEO = Convert.ToInt16(centros.CODNUCLEO),
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = socios.PORCENTAGEM,
                                    VALOR = (resDistSocio * (socios.PORCENTAGEM / 100)),
                                };

                                totDist33CCusto.Add(calculo);

                            }
                        }

                        res = connection.Execute(insertDistSocios, totDist33);

                        res = connection.Execute(insertDistCC, totDist33CCusto);

                        //###################################################################################

                        //############## FUNDOS DE RESERVA ##########################################

                        var lstFundoCusteio = Helper.DLookupLegado<FundosReservaDTO>("CFUNDOSRESERVA",
                       $"ATIVO = 1");

                        decimal totFundoCusteio = 0;
                        var totFundosResCCusto = new List<Mapa1CentroCustoDTO>();

                        if (lstFundoCusteio.Count > 0)
                        {
                            decimal porcent = 0;

                            foreach (var fundo in lstFundoCusteio)
                            {
                                porcent += Convert.ToDecimal(fundo.PORCENT, CultureInfo.InvariantCulture);
                            }

                            totFundoCusteio = (totResLiquido - totfundo33) * (porcent / 100);
                            totais = new Mapa1TotaisDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "8",
                                TOTAIS = (totResLiquido - totfundo33) * (porcent / 100),
                                PARTIC = porcent
                            };

                            foreach (var centros in CentrosCusto)
                            {
                                var resLiq = totaisResLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                                var custo = totfundo33CCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                                var val = (resLiq - custo) * (porcent / 100);

                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = "8",
                                    CODNUCLEO = centros.CODNUCLEO,
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = decimal.Round((decimal.Round(val, 2) * 100) / totais.TOTAIS, 2),
                                    VALOR = val,
                                };

                                totFundosResCCusto.Add(calculo);

                            }

                            res = connection.Execute(insertTotais, totais);

                            res = connection.Execute(insertQuery, totFundosResCCusto);
                        }


                        //###################################################################################

                        //############## RESULTADO LIQUIDO A DISTRIBUIR ##########################################

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "9",
                            PARTIC = 0,
                            TOTAIS = (totResLiquido - totfundo33 - totFundoCusteio)
                        };

                        var totFundoCusteioCCusto = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            var resLiq = totaisResLiqCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                            var fundo33 = totfundo33CCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;
                            var fundoCusteio = totFundosResCCusto.Where(x => x.CODNUCLEO == centros.CODNUCLEO).FirstOrDefault().VALOR;

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "9",
                                CODNUCLEO = centros.CODNUCLEO,
                                NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                PORCENT = decimal.Round((decimal.Round((resLiq - fundo33 - fundoCusteio), 2) * 100) / totais.TOTAIS, 2),
                                VALOR = (resLiq - fundo33 - fundoCusteio),
                            };

                            totFundoCusteioCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totFundoCusteioCCusto);
                        //###################################################################################

                        //############## MAPA 2 #############################################################

                        lstSocios = Helper.DLookupLegado<ParticipacaoViewDTO>(
                       @"select 
                        CSOCIOS.CODSOCIO,
                        CSOCIOS.NOME,
                        CSOCIOSPARTICIPACAO.CODPART,
                        CSOCIOSPARTICIPACAO.PORCENTAGEM,
                        CGRUPOS.CODGRUPO,
                        CGRUPOS.GRUPO,
                        CNUCLEOS.CODNUCLEO,
                        CNUCLEOS.NUCLEO
                        from CSOCIOS
                        inner join CSOCIOSPARTICIPACAO on 
                        CSOCIOSPARTICIPACAO.CODSOCIO = CSOCIOS.CODSOCIO
                        inner join CGRUPOS on
                        CGRUPOS.CODGRUPO = CSOCIOSPARTICIPACAO.CODGRUPO
                        inner join CNUCLEOS on
                        CNUCLEOS.CODNUCLEO = CSOCIOSPARTICIPACAO.CODNUCLEO
                        where CSOCIOSPARTICIPACAO.CODNUCLEO <> 99 and CSOCIOS.ATIVO = 1 
                        order by CGRUPOS.CODGRUPO,CSOCIOS.NOME;");

                        insertDistSocios = @"INSERT INTO MAPA2DIST 
                        (CODMAPA2, CODSOCIO,CODGRUPO,PORCENTAGEM, TOTAIS)
                        VALUES 
                        (@CODMAPA2, @CODSOCIO, @CODGRUPO, @PORCENTAGEM, @TOTAIS);";

                        insertDistCC = @"INSERT INTO MAPA2DISTCCUSTO 
                        (CODMAPA2, CODSOCIO,CODNUCLEO,NUCLEO,PORCENT, VALOR)
                        VALUES 
                        (@CODMAPA2, @CODSOCIO, @CODNUCLEO,@NUCLEO, @PORCENT, @VALOR);";

                        var Mapa2Dist = new List<Mapa2DistDTO>();
                        var MapaDist2CCusto = new List<Mapa2DistCCDTO>();

                        var lstSociosGroup = lstSocios
                        .GroupBy(item => new { item.CODSOCIO, item.CODGRUPO, item.NOME })
                        .OrderBy(grupo => grupo.Key.CODSOCIO)
                        .Select(grupo => new {
                            CODSOCIO = grupo.Key.CODSOCIO,
                            CODGRUPO = grupo.Key.CODGRUPO,
                            NOME = grupo.Key.NOME,
                            PORCENTAGEM = grupo.Sum(item => item.PORCENTAGEM)
                        }).ToList();


                        foreach (var socios in lstSociosGroup)
                        {
                            decimal total = 0;

                            foreach (var a in lstSocios.Where(x => x.CODSOCIO == socios.CODSOCIO))
                            {
                                var nucleosocio = totFundoCusteioCCusto.Where(x => x.CODNUCLEO == a.CODNUCLEO.ToString()).FirstOrDefault();

                                var calculo = new Mapa2DistCCDTO
                                {
                                    CODMAPA2 = CodNovoMapa,
                                    CODSOCIO = socios.CODSOCIO,
                                    CODNUCLEO = Convert.ToInt16(a.CODNUCLEO),
                                    NUCLEO = a.NUCLEO ?? "SEM DESCRIÇÃO",
                                    PORCENT = a.PORCENTAGEM,
                                    VALOR = ((nucleosocio == null ? 0 : nucleosocio.VALOR) * (a.PORCENTAGEM / 100)),
                                };

                                MapaDist2CCusto.Add(calculo);

                                total += ((nucleosocio == null ? 0 : nucleosocio.VALOR) * (a.PORCENTAGEM / 100));
                            }

                            var dist = new Mapa2DistDTO
                            {
                                CODMAPA2 = CodNovoMapa,
                                CODSOCIO = socios.CODSOCIO,
                                CODGRUPO = socios.CODGRUPO,
                                PORCENTAGEM = 0,
                                TOTAIS = total
                            };

                            Mapa2Dist.Add(dist);

                        }

                        res = connection.Execute(insertDistSocios, Mapa2Dist);

                        res = connection.Execute(insertDistCC, MapaDist2CCusto);

                        //###################################################################################


                        query = $"update MAPA1 set " +
                            $"RECEITABRUTA = @RECEITABRUTA, " +
                            $"RECEITALIQUIDA = @RECEITALIQUIDA, " +
                            $"BASEIMPOSTOS = @BASEIMPOSTOS " +
                            $"WHERE CODIGO = @CODIGO";

                        var par = new
                        {
                            RECEITABRUTA = CalcReceitaTotal,
                            RECEITALIQUIDA = totReceitaLiquida,
                            BASEIMPOSTOS = TotalBaseCalcImpostos,
                            CODIGO = CodNovoMapa
                        };

                        var btt = connection.Execute(query, par);
                    }
                    //else 
                    //{
                    //    erro += String.IsNullOrEmpty(contas.Error) ? "" : $"{contas.Error}\n" ;
                    //}

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = ok,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    DeletarMapa1Legado(_CodNovoMapa);
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }
        public ResponseDtoWithData<RelatorioMapa1AnualDTO> GetReceitaAnualLegado(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = @"
                SELECT 
                    M.CODIGO,
                    M.DTINICIAL,
                    M.DTFINAL,
                    M.FECHADO,
                    M.ESCOLHIDO,
                    C.CODMAPA1,
                    C.CGERENCIAL,
                    C.CODNUCLEO,
                    C.NUCLEO,
                    C.VALOR,
                    C.PORCENT,
                    FORMAT(C.VALOR, 'N2', 'pt-BR') AS VALORFORMAT,
                    C.PORCENT,
                    FORMAT(C.PORCENT, 'N2', 'pt-BR') AS PORCENTF

                FROM 
                    [MAPA1] M
                INNER JOIN 
                    [MAPA1CCUSTO] C ON M.CODIGO = C.CODMAPA1
                WHERE 
                    M.FECHADO = 1 
                    AND M.ESCOLHIDO = 1
                    AND C.CGERENCIAL = '1.1'
                    AND M.DTINICIAL >= @DataInicial
                    AND M.DTFINAL <= @DataFinal
                ORDER BY 
                    M.DTINICIAL ASC,
                    M.DTFINAL ASC,
                CASE 
                    WHEN C.CODNUCLEO = 1 THEN 1
                    WHEN C.CODNUCLEO = 5 THEN 2
                    WHEN C.CODNUCLEO = 2 THEN 3
                    WHEN C.CODNUCLEO = 6 THEN 4
                    WHEN C.CODNUCLEO = 3 THEN 5
                    WHEN C.CODNUCLEO = 7 THEN 6
                    WHEN C.CODNUCLEO = 4 THEN 7
                    WHEN C.CODNUCLEO = 8 THEN 8
                    ELSE 9
                END";

                    var parametros = new
                    {
                        DataInicial = Convert.ToDateTime(datainicial),
                        DataFinal = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                    var rawData = connection.Query(query, parametros);

                    var resultado = rawData
                        .GroupBy(r => new
                        {
                            Codigo = (int)r.CODIGO,
                            DtInicial = Convert.ToString(r.DTINICIAL),
                            DtFinal = Convert.ToString(r.DTFINAL),
                            Fechado = (bool)r.FECHADO,
                            Escolhido = (bool)r.ESCOLHIDO
                        })
                        .Select(g =>
                        {
                            var centros = g.Select(c => new RelMapa1AnualCCDTO
                            {
                                CodMapa1 = c.CODMAPA1,
                                CGerencial = c.CGERENCIAL,
                                CodNucleo = c.CODNUCLEO,
                                Nucleo = c.NUCLEO,
                                Valor = (decimal)c.VALOR,
                                ValorFormat = c.VALORFORMAT,
                                Porcent = (decimal)c.PORCENT,
                                Porcentf = c.PORCENTF
                            }).ToList();

                            // Calcular totais
                            var totalValor = centros.Sum(x => x.Valor);
                            var totalPorcent = centros.Sum(x => x.Porcent);

                            // Adicionar linha de total
                            centros.Add(new RelMapa1AnualCCDTO
                            {
                                CodMapa1 = 0,
                                CGerencial = "TOTAL",
                                CodNucleo = 0,
                                Nucleo = "Total Geral",
                                Valor = totalValor,
                                ValorFormat = totalValor.ToString("N2", new CultureInfo("pt-BR")),
                                Porcent = totalPorcent,
                                Porcentf = "0,00"
                            });

                            return new RelMapa1AnualDTO
                            {
                                Codigo = g.Key.Codigo,
                                DtInicial = g.Key.DtInicial,
                                DtFinal = g.Key.DtFinal,
                                Fechado = g.Key.Fechado,
                                Escolhido = g.Key.Escolhido,
                                CentrosCusto = centros
                            };
                        })
                        .ToList();

                    connection.Close();
                    connection.Dispose();


                    var resumoPorNucleo = rawData
                    .GroupBy(c => new { CodNucleo = c.CODNUCLEO, Nucleo = c.NUCLEO })
                    .Select(g => new RelMapa1AnualCCDTO
                    {
                        CodMapa1 = 0,
                        CGerencial = "RESUMO",
                        CodNucleo = g.Key.CodNucleo,
                        Nucleo = g.Key.Nucleo,
                        Valor = g.Sum(x => (decimal)x.VALOR),
                        ValorFormat = g.Sum(x => (decimal)x.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        Porcent = g.Sum(x => (decimal)x.PORCENT),
                        Porcentf = g.Sum(x => (decimal)x.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(x =>
                                x.CodNucleo == 1 ? 1 :
                                x.CodNucleo == 5 ? 2 :
                                x.CodNucleo == 2 ? 3 :
                                x.CodNucleo == 6 ? 4 :
                                x.CodNucleo == 3 ? 5 :
                                x.CodNucleo == 7 ? 6 :
                                x.CodNucleo == 4 ? 7 :
                                x.CodNucleo == 8 ? 8 : 9
                            ).ToList();


                    var totalValor = resumoPorNucleo.Sum(x => x.Valor);

                    var centros = new RelMapa1AnualCCDTO
                    {
                        CodMapa1 = 0,
                        CGerencial = "TOTAL",
                        CodNucleo = 0,
                        Nucleo = "Total Geral",
                        Valor = (decimal)totalValor,
                        ValorFormat = totalValor.ToString("N2", new CultureInfo("pt-BR")),
                        Porcent = 0,
                        Porcentf = "0,00"
                    };

                    resumoPorNucleo.Add(centros);

                    var retorno = new List<RelatorioMapa1AnualDTO>();

                    retorno.Add(new RelatorioMapa1AnualDTO
                    {
                        Relatorio = resultado,
                        TotalCentosCusto = resumoPorNucleo
                    });

                    return new ResponseDtoWithData<RelatorioMapa1AnualDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = retorno
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RelatorioMapa1AnualDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}"
                    };
                }
            }
        }
        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1Legado(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO,FECHADO,ESCOLHIDO " +
                        $"from MAPA1 " +
                        $"where DTINICIAL >= @DTINICIAL and DTFINAL < @DTFINAL " +
                        "order by CODIGO";

                    var parametros = new
                    {
                        DTINICIAL = Convert.ToDateTime(datainicial),
                        DTFINAL = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                    var result = connection.Query<Mapa1DTO>(query, parametros);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<Mapa1DTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<Mapa1DTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
        public ResponseDtoWithData<Mapa1Participacoes> GetAllMapa1Legado(int codigo)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    //############## BUSCA MAPA1 ###########################################
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO " +
                        $"from MAPA1 where CODIGO = '{codigo}';";

                    var mapa1 = connection.Query<Mapa1DTO>(query);
                    //############## BUSCA MAPA1 ###########################################

                    //############## BUSCA PARTICIPAÇÕES ###########################################
                    query = @$"select 
                            ROW_NUMBER() OVER (ORDER BY CGERENCIAL.CGERENCIAL) AS CODIGO,
                            MAPA1TOTAIS.CODMAPA1,
                            CGERENCIAL.CGERENCIAL,
                            CGERENCIAL.DESCRICAO,
                            CIMPOSTOS.CODIMPOSTO,
                            CIMPOSTOS.DESCRICAO AS IMPOSTO,
                            MAPA1TOTAIS.PARTIC,
                            FORMAT(MAPA1TOTAIS.PARTIC, 'N', 'pt-BR') AS PARTICF,
                            MAPA1TOTAIS.TOTAIS,
                            FORMAT(MAPA1TOTAIS.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                            from CGERENCIAL
                            LEFT JOIN MAPA1TOTAIS ON
                            CGERENCIAL.CGERENCIAL = MAPA1TOTAIS.CGERENCIAL 
                            LEFT JOIN CIMPOSTOS ON 
                            MAPA1TOTAIS.CODIMPOSTO = CIMPOSTOS.CODIMPOSTO 
                            WHERE MAPA1TOTAIS.CODMAPA1 = {codigo} 
                            order by CGERENCIAL.cgerencial";

                    var totais = connection.Query<Mapa1TotaisDTO>(query);
                    //############## BUSCA PARTICIPAÇÕES ###########################################

                    //############## BUSCA CENTROS DE CUSTO ###########################################
                    query = $@"SELECT *, CODNUCLEO, 
                     FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                     FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                     FROM MAPA1CCUSTO 
                     WHERE CODMAPA1 = {codigo} 
                     ORDER BY CASE 
                        WHEN CODNUCLEO = 1 THEN 1 
                        WHEN CODNUCLEO = 5 THEN 2 
                        WHEN CODNUCLEO = 2 THEN 3 
                        WHEN CODNUCLEO = 6 THEN 4 
                        WHEN CODNUCLEO = 3 THEN 5 
                        WHEN CODNUCLEO = 7 THEN 6 
                        WHEN CODNUCLEO = 4 THEN 7 
                        WHEN CODNUCLEO = 8 THEN 8 
                     END, cgerencial, nucleo;";

                    var totcentroscusto = connection.Query<Mapa1CentroCustoDTO>(query);
                    //############## BUSCA CENTROS DE CUSTO ###########################################

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################
                    query = $@"select 
                    MAPA1DIST.CODIGO, 
                    MAPA1DIST.CODMAPA1,
                    MAPA1DIST.CODSOCIO,
                    CSOCIOS.NOME,
                    MAPA1DIST.CODGRUPO,
                    CGRUPOS.DESCRICAO AS GRUPO,
                    MAPA1DIST.PORCENTAGEM,
                    FORMAT(MAPA1DIST.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                    MAPA1DIST.TOTAIS,
                    FORMAT(MAPA1DIST.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                    from MAPA1DIST
                    INNER JOIN CSOCIOS ON
                    MAPA1DIST.CODSOCIO = CSOCIOS.CODSOCIO
                    INNER JOIN CGRUPOS ON
                    MAPA1DIST.CODGRUPO = CGRUPOS.CODGRUPO 
                    WHERE MAPA1DIST.CODMAPA1 = {codigo} 
                    order by MAPA1DIST.CODIGO";

                    var totdist = connection.Query<Mapa1DistDTO>(query);

                    var novodist1 = new Mapa1DistDTO
                    {
                        CODGRUPO = 0,
                        CODIGO = (totdist.Count() + 1),
                        CODMAPA1 = codigo,
                        CODSOCIO = 0,
                        GRUPO = "TOTAIS",
                        NOME = "-",
                        PORCENTAGEM = 0,
                        PORCENTF = "-",
                        TOTAIS = totdist.Sum(x => x.TOTAIS),
                        VALORFORMAT = totdist.Sum(x => x.TOTAIS).ToString("N2", new CultureInfo("pt-BR"))

                    };

                    var dist1 = new List<Mapa1DistDTO>();
                    dist1 = totdist.ToList();
                    dist1.Add(novodist1);

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################


                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##########################
                    query = $@"SELECT *, 
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                    FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                    FROM MAPA1DISTCCUSTO 
                    WHERE CODMAPA1 = {codigo} 
                    ORDER BY 
                    CASE    
                    WHEN CODNUCLEO = 1 THEN 1    
                    WHEN CODNUCLEO = 5 THEN 2    
                    WHEN CODNUCLEO = 2 THEN 3    
                    WHEN CODNUCLEO = 6 THEN 4    
                    WHEN CODNUCLEO = 3 THEN 5    
                    WHEN CODNUCLEO = 7 THEN 6    
                    WHEN CODNUCLEO = 4 THEN 7    
                    WHEN CODNUCLEO = 8 THEN 8 
                    END, nucleo,codsocio;";

                    var totdistcc = connection.Query<Mapa1DistCCDTO>(query);

                    var novodist1cc = new List<Mapa1DistCCDTO>();

                    novodist1cc = totdistcc.ToList();

                    var totaisPorNucleo = totdistcc
                    .GroupBy(m => m.CODNUCLEO)
                    .Select(grupo => new Mapa1DistCCDTO
                    {
                        CODIGO = (totdistcc.Count() + 1),
                        CODMAPA1 = codigo,
                        CODNUCLEO = grupo.Key,
                        VALOR = grupo.Sum(m => m.VALOR),
                        VALORFORMAT = grupo.Sum(m => m.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        PORCENT = grupo.Sum(m => m.PORCENT),
                        PORCENTF = grupo.Sum(m => m.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(g => g.CODNUCLEO)
                    .ToList();

                    foreach (var item in totaisPorNucleo.ToList())
                    {
                        novodist1cc.Add(item);
                    }


                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##################################

                    //############## BUSCA DISTRIBUIÇÃO MAPA2 PARTICIPAÇÕES ###########################################

                    query = $@"select 
                    MAPA2DIST.CODIGO, 
                    MAPA2DIST.CODMAPA2,
                    MAPA2DIST.CODSOCIO,
                    CSOCIOS.NOME,
                    MAPA2DIST.CODGRUPO,
                    CGRUPOS.DESCRICAO AS GRUPO,
                    MAPA2DIST.PORCENTAGEM,
                    FORMAT(MAPA2DIST.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                    MAPA2DIST.TOTAIS,
                    FORMAT(MAPA2DIST.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                    from MAPA2DIST
                    INNER JOIN CSOCIOS ON
                    MAPA2DIST.CODSOCIO = CSOCIOS.CODSOCIO
                    INNER JOIN CGRUPOS ON
                    MAPA2DIST.CODGRUPO = CGRUPOS.CODGRUPO 
                    WHERE MAPA2DIST.CODMAPA2 = {codigo} 
                    order by MAPA2DIST.CODIGO";

                    var totdist2 = connection.Query<Mapa2DistDTO>(query);

                    var novodist2 = new Mapa2DistDTO
                    {
                        CODGRUPO = 0,
                        CODIGO = (totdist2.Count() + 1),
                        CODMAPA2 = codigo,
                        CODSOCIO = 0,
                        GRUPO = "TOTAIS",
                        NOME = "-",
                        PORCENTAGEM = 0,
                        PORCENTF = "-",
                        TOTAIS = totdist2.Sum(x => x.TOTAIS),
                        VALORFORMAT = totdist2.Sum(x => x.TOTAIS).ToString("N2", new CultureInfo("pt-BR"))

                    };

                    var dist2 = new List<Mapa2DistDTO>();
                    dist2 = totdist2.ToList();
                    dist2.Add(novodist2);

                    //############## BUSCA DISTRIBUIÇÃO MAPA2 PARTICIPAÇÕES ###########################################


                    //############## BUSCA DISTRIBUIÇÃO MAPA2 CENTROS DE CUSTO ###########################################
                    query = $@"SELECT *, 
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, 
                    FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF 
                    FROM MAPA2DISTCCUSTO 
                    WHERE CODMAPA2 = {codigo} 
                    ORDER BY 
                    CASE    
                    WHEN CODNUCLEO = 1 THEN 1    
                    WHEN CODNUCLEO = 5 THEN 2    
                    WHEN CODNUCLEO = 2 THEN 3    
                    WHEN CODNUCLEO = 6 THEN 4    
                    WHEN CODNUCLEO = 3 THEN 5    
                    WHEN CODNUCLEO = 7 THEN 6    
                    WHEN CODNUCLEO = 4 THEN 7    
                    WHEN CODNUCLEO = 8 THEN 8 
                    END, nucleo,codsocio;";

                    var totdist2cc = connection.Query<Mapa2DistCCDTO>(query);

                    var novodist2cc = new List<Mapa2DistCCDTO>();

                    novodist2cc = totdist2cc.ToList();

                    var totaisPorNucleo2 = totdist2cc
                    .GroupBy(m => m.CODNUCLEO)
                    .Select(grupo => new Mapa2DistCCDTO
                    {
                        CODIGO = (totdistcc.Count() + 1),
                        CODMAPA2 = codigo,
                        CODNUCLEO = grupo.Key,
                        VALOR = grupo.Sum(m => m.VALOR),
                        VALORFORMAT = grupo.Sum(m => m.VALOR).ToString("N2", new CultureInfo("pt-BR")),
                        PORCENT = grupo.Sum(m => m.PORCENT),
                        PORCENTF = grupo.Sum(m => m.PORCENT).ToString("N2", new CultureInfo("pt-BR"))
                    })
                    .OrderBy(g => g.CODNUCLEO)
                    .ToList();

                    foreach (var item in totaisPorNucleo2.ToList())
                    {
                        novodist2cc.Add(item);
                    }


                    //############## BUSCA DISTRIBUIÇÃO MAPA2 CENTROS DE CUSTO ###########################################


                    var result = new Mapa1Participacoes
                    {
                        MAPA1 = mapa1.FirstOrDefault(),
                        TOTAIS = totais.ToList(),
                        CENTROSCUSTO = totcentroscusto.ToList(),
                        DISTRIB = dist1,
                        DISTRIBCC = novodist1cc.ToList(),
                        DISTRIB2 = dist2.ToList(),
                        DISTRIB2CC = novodist2cc.ToList(),
                    };

                    var lstResult = new List<Mapa1Participacoes>();

                    lstResult.Add(result);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<Mapa1Participacoes>
                    {
                        IsOk = true,
                        Error = "",
                        Data = lstResult
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<Mapa1Participacoes>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
        public ResponseDto FecharMapaLegado(Mapa1DTO Mapa1)
        {
            using var connection = _context.CreateLegadoConnection();
            {
                try
                {
                    var query = "update MAPA1 set " +
                        "FECHADO = @FECHADO," +
                        "ESCOLHIDO = @ESCOLHIDO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODIGO = @CODIGO";

                    var tipo = new
                    {
                        CODIGO = Mapa1.CODIGO,
                        FECHADO = true,
                        ESCOLHIDO = true,
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                    };

                    var result = connection.Execute(query, tipo);

                    query = "update MAPA1 set " +
                        "FECHADO = @FECHADO," +
                        "ESCOLHIDO = @ESCOLHIDO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  DTINICIAL >= @DTINICIAL AND DTFINAL < @DTFINAL and CODIGO <> @CODIGO";

                    var tipo2 = new
                    {
                        CODIGO = Mapa1.CODIGO,
                        FECHADO = true,
                        ESCOLHIDO = false,
                        DTINICIAL = Convert.ToDateTime(Mapa1.DTINICIAL),
                        DTFINAL = Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1),
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                    };

                    result = connection.Execute(query, tipo2);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }
        public ResponseDto ReabrirMapaLegado(Mapa1DTO Mapa1)
        {
            using var connection = _context.CreateLegadoConnection();
            {
                try
                {
                    var query = "update MAPA1 set " +
                         "FECHADO = @FECHADO," +
                         "ESCOLHIDO = @ESCOLHIDO," +
                         "CODUSUARIOALT = @CODUSUARIOALT," +
                         "DTALTERACAO =  @DTALTERACAO " +
                         "where  DTINICIAL >= @DTINICIAL AND DTFINAL < @DTFINAL";

                    var tipo = new
                    {
                        FECHADO = false,
                        ESCOLHIDO = false,
                        DTINICIAL = Convert.ToDateTime(Mapa1.DTINICIAL),
                        DTFINAL = Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1),
                        CODUSUARIOALT = Mapa1.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                    };

                    var result = connection.Execute(query, tipo);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }
        public ResponseDto DeletarMapa1Legado(int codigo)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    var query = $"delete MAPA1 where CODIGO = {codigo}";
                    var result = connection.Execute(query);

                    query = $"delete MAPA1CCUSTO where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1DIST where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1DISTCCUSTO where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA1TOTAIS where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA2DIST where CODMAPA2 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA2DISTCCUSTO where CODMAPA2 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete RMAPACPAGAR where IDMAPA = {codigo}";
                    result = connection.Execute(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
            }
        }

        //############################################################


    }
}
