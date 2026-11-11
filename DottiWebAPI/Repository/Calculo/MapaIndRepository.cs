
using Dapper;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Services;
using FastReport.Data;
using Microsoft.Data.SqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Crmf;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Runtime.Intrinsics.X86;
using System.Security.Policy;
using static DottiWebAPI.Controllers.MapaIndController;


namespace DottiWebAPI.Repository.Login
{
    public class MapaIndRepository : MapaIndInterface
    {
        private readonly DapperContext _context;
        private readonly ContasReceberInterface _IContasReceber;
        private readonly RendimentosInterface _IReceitasFinanceiras;
        private readonly ContasPagarInterface _IContasPagar;
        private readonly OutrasReceitasInterface _IOutrasReceitas;

        public MapaIndRepository(DapperContext context, ContasReceberInterface ContasReceber, RendimentosInterface ReceitasFinanceiras,ContasPagarInterface contasPagar, OutrasReceitasInterface IOutrasReceita)
        {
            _context = context;
            _IContasReceber = ContasReceber;
            _IReceitasFinanceiras = ReceitasFinanceiras;
            _IContasPagar = contasPagar;
            _IOutrasReceitas = IOutrasReceita;
        }

        public ResponseDtoWithData<MapaIndDTO> BuscarPeriodoMapas(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $@"SELECT CODIGO,DTINICIAL,DTFINAL, FORMAT(DTINICIAL, 'MM/yyyy') AS PERIODO
                                    FROM MAPA1
                                    WHERE DTINICIAL >= @DTINICIAL and DTFINAL < @DTFINAL 
                                    and FECHADO = 1 AND ESCOLHIDO = 1 
                                    ORDER BY DTINICIAL";

                    var parametros = new
                    {
                        DTINICIAL = Convert.ToDateTime(datainicial),
                        DTFINAL = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                    var result = connection.Query<MapaIndDTO>(query, parametros);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<MapaIndDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<MapaIndDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<SocioComPeriodosDTO> BuscarSociosPeriodos(BuscarSociosMapas codigo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    //string query = @"
                    //    SELECT D.CODMAPA2 as CODMAPA,S.CODSOCIO, S.NOME, FORMAT(M.DTINICIAL, 'MM/yyyy') AS PERIODO
                    //    FROM CSOCIOS S
                    //    JOIN MAPA2DIST D ON S.CODSOCIO = D.CODSOCIO
                    //    JOIN MAPA1 M ON D.CODMAPA2 = M.CODIGO
                    //    WHERE S.ATIVO = 1 AND M.FECHADO = 1 AND M.ESCOLHIDO = 1 AND 
                    //    M.DTINICIAL >= @dataInicial AND M.DTFINAL < @dataFinal AND S.CODSOCIO in @Codigos 
                    //    ORDER BY S.CODSOCIO, M.DTINICIAL;
                    //";
                    string query = @"
                        SELECT D.CODMAPA1 as CODMAPA,S.CODSOCIO, S.NOME, FORMAT(M.DTINICIAL, 'MM/yyyy') AS PERIODO
                        FROM CSOCIOS S
                        JOIN MAPA1DIST D ON S.CODSOCIO = D.CODSOCIO
                        JOIN MAPA1 M ON D.CODMAPA1 = M.CODIGO
                        WHERE S.ATIVO = 1 AND M.FECHADO = 1 AND M.ESCOLHIDO = 1 AND 
                        M.DTINICIAL >= @dataInicial AND M.DTFINAL < @dataFinal AND S.CODSOCIO in @Codigos 
                        ORDER BY S.CODSOCIO, M.DTINICIAL;
                    ";


                    var parametros = new
                    {
                        Codigos = codigo.CODSOCIOS,
                        dataInicial = Convert.ToDateTime(codigo.DATAINICIAL),
                        dataFinal = Convert.ToDateTime(codigo.DATAFINAL).AddDays(1)
                    };

                    var result = connection.Query<PeriodoDTO>(query, parametros);

                    var agrupado = result
                    .GroupBy(r => new { CODSOCIO = (int)r.CODSOCIO, NOME = r.NOME })
                    .Select(g => new SocioComPeriodosDTO
                    {
                        CODSOCIO = g.Key.CODSOCIO,
                        NOME = g.Key.NOME,
                        PERIODOS = g.Select(p => new PeriodoDTO
                        {
                            CODMAPA = (int)p.CODMAPA,
                            CODSOCIO = (int)p.CODSOCIO,
                            NOME = p.NOME,
                            PERIODO = p.PERIODO
                        }).ToList()
                    }).ToList();


                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<SocioComPeriodosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = agrupado
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<SocioComPeriodosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<Mapa1Participacoes> GetMapaInd(int codigo, int codsocio)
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
                    query = @$"SELECT
                            ROW_NUMBER() OVER (
                                ORDER BY 
                                    CASE 
                                        WHEN CGERENCIAL.CGERENCIAL = '2.2' THEN
                                            CASE MAPA1TOTAIS.CODIMPOSTO
                                                WHEN 9 THEN 1
                                                WHEN 16 THEN 2
                                                WHEN 14 THEN 3
                                                ELSE 999
                                            END
                                        ELSE 0
                                    END,
                                    CGERENCIAL.CGERENCIAL
                            ) AS CODIGO,
                            MAPA1TOTAIS.CODMAPA1,
                            CGERENCIAL.CGERENCIAL,
                            CGERENCIAL.DESCRICAO,
                            CIMPOSTOS.CODIMPOSTO,
                            CIMPOSTOS.DESCRICAO AS IMPOSTO,
                            MAPA1TOTAIS.PARTIC,
                            FORMAT(MAPA1TOTAIS.PARTIC, 'N', 'pt-BR') AS PARTICF,
                            MAPA1TOTAIS.TOTAIS,
                            FORMAT(MAPA1TOTAIS.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                        FROM CGERENCIAL
                        LEFT JOIN MAPA1TOTAIS ON CGERENCIAL.CGERENCIAL = MAPA1TOTAIS.CGERENCIAL
                        LEFT JOIN CIMPOSTOS ON MAPA1TOTAIS.CODIMPOSTO = CIMPOSTOS.CODIMPOSTO
                        WHERE MAPA1TOTAIS.CODMAPA1 = {codigo}
                        ORDER BY CGERENCIAL.CGERENCIAL,
                            CASE 
                                WHEN CGERENCIAL.CGERENCIAL = '2.2' THEN
                                    CASE MAPA1TOTAIS.CODIMPOSTO
                                        WHEN 9 THEN 1
                                        WHEN 16 THEN 2
                                        WHEN 14 THEN 3
                                        ELSE 999
                                    END
                                ELSE 0
                            END
                            ;
                        ";

                    var totais = connection.Query<Mapa1TotaisDTO>(query);

                    var listaOrdenada = totais.OrderBy(x => x.CGERENCIAL, Comparer<string>.Create(Helper.CompareHierarquiaCGerencial)).ToList();

                    //############## BUSCA PARTICIPAÇÕES ###########################################

                    //############## BUSCA CENTROS DE CUSTO ###########################################
                    query = $@"SELECT *, CODNUCLEO, " +
                     $"FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, " +
                     $"FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF " +
                     $"FROM MAPA1CCUSTO " +
                     $"WHERE CODMAPA1 = {codigo} " +
                     $"ORDER BY CASE " +
                     $"   WHEN CODNUCLEO = 1 THEN 1 " +
                     $"   WHEN CODNUCLEO = 5 THEN 2 " +
                     $"   WHEN CODNUCLEO = 2 THEN 3 " +
                     $"   WHEN CODNUCLEO = 6 THEN 4 " +
                     $"   WHEN CODNUCLEO = 3 THEN 5 " +
                     $"   WHEN CODNUCLEO = 7 THEN 6 " +
                     $"   WHEN CODNUCLEO = 4 THEN 7 " +
                     $"   WHEN CODNUCLEO = 8 THEN 8 " +
                     $"   WHEN CODNUCLEO = 13 THEN 9 " +
                     $"END, cgerencial, nucleo;";

                    var totcentroscusto = connection.Query<Mapa1CentroCustoDTO>(query);
                    //############## BUSCA CENTROS DE CUSTO ###########################################

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################
                    query = $@"SELECT 
                            CODIGO,
                            CODMAPA,
                            CODSOCIO,
                            NOME,
                            ADIANTAMENTO,
                            CODGRUPO,
                            GRUPO,
                            PORCENTAGEM,
                            FORMAT(PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                            TOTAIS,
                            FORMAT(TOTAIS, 'N', 'pt-BR') AS VALORFORMAT,
                            ORIGEM
                        FROM (
                            -- FUNDO
                            SELECT 
                                M1.CODIGO,
                                M1.CODMAPA1 AS CODMAPA,
                                M1.CODSOCIO,
                                S.NOME,
                                S.ADIANTAMENTO,
                                M1.CODGRUPO,
                                G.DESCRICAO AS GRUPO,
                                M1.PORCENTAGEM,
                                M1.TOTAIS,
                                'FUNDO' AS ORIGEM
                            FROM MAPA1DIST M1
                            INNER JOIN CSOCIOS S ON M1.CODSOCIO = S.CODSOCIO
                            INNER JOIN CGRUPOS G ON M1.CODGRUPO = G.CODGRUPO
                            WHERE M1.CODMAPA1 = {codigo} AND M1.CODSOCIO = {codsocio}

                            UNION ALL

                            -- NUCLEOS
                            SELECT 
                                M2.CODIGO,
                                M2.CODMAPA2 AS CODMAPA,
                                M2.CODSOCIO,
                                S.NOME,
                                S.ADIANTAMENTO,
                                M2.CODGRUPO,
                                G.DESCRICAO AS GRUPO,
                                M2.PORCENTAGEM,
                                M2.TOTAIS,
                                'NUCLEOS' AS ORIGEM
                            FROM MAPA2DIST M2
                            INNER JOIN CSOCIOS S ON M2.CODSOCIO = S.CODSOCIO
                            INNER JOIN CGRUPOS G ON M2.CODGRUPO = G.CODGRUPO
                            WHERE M2.CODMAPA2 = {codigo} AND M2.CODSOCIO = {codsocio}

                            UNION ALL

                            -- TOTAL (somando FUNDO + NUCLEOS em uma única linha)
                            SELECT 
                                NULL AS CODIGO,
                                NULL AS CODMAPA,
                                C.CODSOCIO,
                                C.NOME,
                                C.ADIANTAMENTO,
                                NULL AS CODGRUPO,
                                'TOTAL' AS GRUPO,
                                SUM(COMB.PORCENTAGEM) AS PORCENTAGEM,
                                SUM(COMB.TOTAIS) AS TOTAIS,
                                'TOTAL' AS ORIGEM
                            FROM (
                                SELECT M1.CODSOCIO, S.NOME, S.ADIANTAMENTO, M1.PORCENTAGEM, M1.TOTAIS
                                FROM MAPA1DIST M1
                                INNER JOIN CSOCIOS S ON M1.CODSOCIO = S.CODSOCIO
                                WHERE M1.CODMAPA1 = {codigo} AND M1.CODSOCIO = {codsocio}

                                UNION ALL

                                SELECT M2.CODSOCIO, S.NOME, S.ADIANTAMENTO, M2.PORCENTAGEM, M2.TOTAIS
                                FROM MAPA2DIST M2
                                INNER JOIN CSOCIOS S ON M2.CODSOCIO = S.CODSOCIO
                                WHERE M2.CODMAPA2 = {codigo} AND M2.CODSOCIO = {codsocio}
                            ) AS COMB
                            INNER JOIN CSOCIOS C ON COMB.CODSOCIO = C.CODSOCIO
                            GROUP BY C.CODSOCIO, C.NOME, C.ADIANTAMENTO
                        ) AS FINAL
                        ORDER BY ORIGEM;
                        ";

                    var totdist = connection.Query<Mapa1DistDTO>(query);

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################


                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##########################
                    query = $@"SELECT *
                            FROM (
                              -- MAPA1
                              SELECT 
                                'FUNDO' AS ORIGEM,
                                CODIGO,
                                CODMAPA1 AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                VALOR,
                                STEP,
                                PORCENT,
                                FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF
                              FROM MAPA1DISTCCUSTO
                              WHERE CODMAPA1 = {codigo} AND CODSOCIO = {codsocio}

                              UNION ALL

                              -- MAPA2
                              SELECT 
                                'NUCLEOS' AS ORIGEM,
                                CODIGO,
                                CODMAPA2 AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                VALOR,
                                STEP,
                                PORCENT,
                                FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF
                              FROM MAPA2DISTCCUSTO
                              WHERE CODMAPA2 = {codigo} AND CODSOCIO = {codsocio}

                              UNION ALL

                              -- TOTAL por núcleo
                              SELECT 
                                'TOTAL' AS ORIGEM,
                                NULL AS CODIGO,
                                NULL AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                SUM(VALOR) AS VALOR,
                                STEP,
                                SUM(PORCENT) AS PORCENT,
                                FORMAT(SUM(VALOR), 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(SUM(PORCENT), 'N', 'pt-BR') AS PORCENTF
                              FROM (
                                SELECT CODSOCIO, CODNUCLEO, NUCLEO, VALOR, NULL AS STEP,PORCENT
                                FROM MAPA1DISTCCUSTO
                                WHERE CODMAPA1 = {codigo} AND CODSOCIO = {codsocio}

                                UNION ALL

                                SELECT CODSOCIO, CODNUCLEO, NUCLEO, VALOR, NULL AS STEP,PORCENT
                                FROM MAPA2DISTCCUSTO
                                WHERE CODMAPA2 = {codigo} AND CODSOCIO = {codsocio}
                              ) AS COMBINADO
                              GROUP BY CODSOCIO, CODNUCLEO, NUCLEO, STEP
                            ) AS RESULTADO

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
                                WHEN ORIGEM = 'TOTAL' THEN 10
                              END,
                              NUCLEO,
                              CODSOCIO;";

                    var totdistcc = connection.Query<Mapa1DistCCDTO>(query);

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##################################

                   


                    var result = new Mapa1Participacoes
                    {
                        MAPA1 = mapa1.FirstOrDefault(),
                        TOTAIS = listaOrdenada,
                        CENTROSCUSTO = totcentroscusto.ToList(),
                        DISTRIB = totdist.ToList(),
                        DISTRIBCC = totdistcc.ToList(),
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



        public ResponseDtoWithData<MapaIndDTO> BuscarPeriodoMapasLegado(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = $@"SELECT CODIGO,DTINICIAL,DTFINAL, FORMAT(DTINICIAL, 'MM/yyyy') AS PERIODO
                                    FROM MAPA1
                                    WHERE DTINICIAL >= @DTINICIAL and DTFINAL < @DTFINAL 
                                    and FECHADO = 1 AND ESCOLHIDO = 1 
                                    ORDER BY DTINICIAL";

                    var parametros = new
                    {
                        DTINICIAL = Convert.ToDateTime(datainicial),
                        DTFINAL = Convert.ToDateTime(datafinal).AddDays(1)
                    };

                    var result = connection.Query<MapaIndDTO>(query, parametros);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<MapaIndDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<MapaIndDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<SocioComPeriodosDTO> BuscarSociosPeriodosLegado(BuscarSociosMapas codigo)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = @"
                        SELECT D.CODMAPA2 as CODMAPA,S.CODSOCIO, S.NOME, FORMAT(M.DTINICIAL, 'MM/yyyy') AS PERIODO
                        FROM CSOCIOS S
                        JOIN MAPA2DIST D ON S.CODSOCIO = D.CODSOCIO
                        JOIN MAPA1 M ON D.CODMAPA2 = M.CODIGO
                        WHERE S.ATIVO = 1 AND M.FECHADO = 1 AND M.ESCOLHIDO = 1 AND 
                        M.DTINICIAL >= @dataInicial AND M.DTFINAL < @dataFinal AND S.CODSOCIO in @Codigos 
                        ORDER BY S.CODSOCIO, M.DTINICIAL;
                    ";


                    var parametros = new
                    {
                        Codigos = codigo.CODSOCIOS,
                        dataInicial = Convert.ToDateTime(codigo.DATAINICIAL),
                        dataFinal = Convert.ToDateTime(codigo.DATAFINAL).AddDays(1)
                    };

                    var result = connection.Query<PeriodoDTO>(query, parametros);

                    var agrupado = result
                    .GroupBy(r => new { CODSOCIO = (int)r.CODSOCIO, NOME = r.NOME })
                    .Select(g => new SocioComPeriodosDTO
                    {
                        CODSOCIO = g.Key.CODSOCIO,
                        NOME = g.Key.NOME,
                        PERIODOS = g.Select(p => new PeriodoDTO
                        {
                            CODMAPA = (int)p.CODMAPA,
                            CODSOCIO = (int)p.CODSOCIO,
                            NOME = p.NOME,
                            PERIODO = p.PERIODO
                        }).ToList()
                    }).ToList();


                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<SocioComPeriodosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = agrupado
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<SocioComPeriodosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<Mapa1Participacoes> GetMapaIndLegado(int codigo, int codsocio)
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
                    query = @$"SELECT
                            ROW_NUMBER() OVER (
                                ORDER BY 
                                    CASE 
                                        WHEN CGERENCIAL.CGERENCIAL = '2.2' THEN
                                            CASE MAPA1TOTAIS.CODIMPOSTO
                                                WHEN 9 THEN 1
                                                WHEN 16 THEN 2
                                                WHEN 14 THEN 3
                                                ELSE 999
                                            END
                                        ELSE 0
                                    END,
                                    CGERENCIAL.CGERENCIAL
                            ) AS CODIGO,
                            MAPA1TOTAIS.CODMAPA1,
                            CGERENCIAL.CGERENCIAL,
                            CGERENCIAL.DESCRICAO,
                            CIMPOSTOS.CODIMPOSTO,
                            CIMPOSTOS.DESCRICAO AS IMPOSTO,
                            MAPA1TOTAIS.PARTIC,
                            FORMAT(MAPA1TOTAIS.PARTIC, 'N', 'pt-BR') AS PARTICF,
                            MAPA1TOTAIS.TOTAIS,
                            FORMAT(MAPA1TOTAIS.TOTAIS, 'N', 'pt-BR') AS VALORFORMAT
                        FROM CGERENCIAL
                        LEFT JOIN MAPA1TOTAIS ON CGERENCIAL.CGERENCIAL = MAPA1TOTAIS.CGERENCIAL
                        LEFT JOIN CIMPOSTOS ON MAPA1TOTAIS.CODIMPOSTO = CIMPOSTOS.CODIMPOSTO
                        WHERE MAPA1TOTAIS.CODMAPA1 = {codigo}
                        ORDER BY CGERENCIAL.CGERENCIAL,
                            CASE 
                                WHEN CGERENCIAL.CGERENCIAL = '2.2' THEN
                                    CASE MAPA1TOTAIS.CODIMPOSTO
                                        WHEN 9 THEN 1
                                        WHEN 16 THEN 2
                                        WHEN 14 THEN 3
                                        ELSE 999
                                    END
                                ELSE 0
                            END
                            ;
                        ";

                    var totais = connection.Query<Mapa1TotaisDTO>(query);
                    //############## BUSCA PARTICIPAÇÕES ###########################################

                    //############## BUSCA CENTROS DE CUSTO ###########################################
                    query = $"SELECT *, CODNUCLEO, " +
                     $"FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT, " +
                     $"FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF " +
                     $"FROM MAPA1CCUSTO " +
                     $"WHERE CODMAPA1 = {codigo} " +
                     $"ORDER BY CASE " +
                     $"   WHEN CODNUCLEO = 1 THEN 1 " +
                     $"   WHEN CODNUCLEO = 5 THEN 2 " +
                     $"   WHEN CODNUCLEO = 2 THEN 3 " +
                     $"   WHEN CODNUCLEO = 6 THEN 4 " +
                     $"   WHEN CODNUCLEO = 3 THEN 5 " +
                     $"   WHEN CODNUCLEO = 7 THEN 6 " +
                     $"   WHEN CODNUCLEO = 4 THEN 7 " +
                     $"   WHEN CODNUCLEO = 8 THEN 8 " +
                     $"END, cgerencial, nucleo;";

                    var totcentroscusto = connection.Query<Mapa1CentroCustoDTO>(query);
                    //############## BUSCA CENTROS DE CUSTO ###########################################

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################
                    query = $@"SELECT 
                            CODIGO,
                            CODMAPA,
                            CODSOCIO,
                            NOME,
                            ADIANTAMENTO,
                            CODGRUPO,
                            GRUPO,
                            PORCENTAGEM,
                            FORMAT(PORCENTAGEM, 'N', 'pt-BR') AS PORCENTF,
                            TOTAIS,
                            FORMAT(TOTAIS, 'N', 'pt-BR') AS VALORFORMAT,
                            ORIGEM
                        FROM (
                            -- MAPA1
                            SELECT 
                                MAPA1DIST.CODIGO,
                                MAPA1DIST.CODMAPA1 AS CODMAPA,
                                MAPA1DIST.CODSOCIO,
                                CSOCIOS.NOME,
                                CSOCIOS.ADIANTAMENTO,
                                MAPA1DIST.CODGRUPO,
                                CGRUPOS.DESCRICAO AS GRUPO,
                                MAPA1DIST.PORCENTAGEM,
                                MAPA1DIST.TOTAIS,
                                'MAPA1' AS ORIGEM
                            FROM MAPA1DIST
                            INNER JOIN CSOCIOS ON MAPA1DIST.CODSOCIO = CSOCIOS.CODSOCIO
                            INNER JOIN CGRUPOS ON MAPA1DIST.CODGRUPO = CGRUPOS.CODGRUPO
                            WHERE MAPA1DIST.CODMAPA1 = {codigo} AND MAPA1DIST.CODSOCIO = {codsocio}

                            UNION ALL

                            -- MAPA2
                            SELECT 
                                MAPA2DIST.CODIGO,
                                MAPA2DIST.CODMAPA2 AS CODMAPA,
                                MAPA2DIST.CODSOCIO,
                                CSOCIOS.NOME,
                                CSOCIOS.ADIANTAMENTO,
                                MAPA2DIST.CODGRUPO,
                                CGRUPOS.DESCRICAO AS GRUPO,
                                MAPA2DIST.PORCENTAGEM,
                                MAPA2DIST.TOTAIS,
                                'MAPA2' AS ORIGEM
                            FROM MAPA2DIST
                            INNER JOIN CSOCIOS ON MAPA2DIST.CODSOCIO = CSOCIOS.CODSOCIO
                            INNER JOIN CGRUPOS ON MAPA2DIST.CODGRUPO = CGRUPOS.CODGRUPO
                            WHERE MAPA2DIST.CODMAPA2 = {codigo} AND MAPA2DIST.CODSOCIO = {codsocio}

                            UNION ALL

                            -- TOTAL
                            SELECT 
                                NULL AS CODIGO,
                                NULL AS CODMAPA,
                                CODSOCIO,
                                NOME,
                                ADIANTAMENTO,
                                CODGRUPO,
                                GRUPO,
                                SUM(PORCENTAGEM) AS PORCENTAGEM,
                                SUM(TOTAIS) AS TOTAIS,
                                'TOTAL' AS ORIGEM
                            FROM (
                                SELECT 
                                    MAPA1DIST.CODSOCIO,
                                    CSOCIOS.NOME,
                                    CSOCIOS.ADIANTAMENTO,
                                    MAPA1DIST.CODGRUPO,
                                    CGRUPOS.DESCRICAO AS GRUPO,
                                    MAPA1DIST.PORCENTAGEM,
                                    MAPA1DIST.TOTAIS
                                FROM MAPA1DIST
                                INNER JOIN CSOCIOS ON MAPA1DIST.CODSOCIO = CSOCIOS.CODSOCIO
                                INNER JOIN CGRUPOS ON MAPA1DIST.CODGRUPO = CGRUPOS.CODGRUPO
                                WHERE MAPA1DIST.CODMAPA1 = {codigo} AND MAPA1DIST.CODSOCIO = {codsocio}

                                UNION ALL

                                SELECT 
                                    MAPA2DIST.CODSOCIO,
                                    CSOCIOS.NOME,
                                    CSOCIOS.ADIANTAMENTO,
                                    MAPA2DIST.CODGRUPO,
                                    CGRUPOS.DESCRICAO AS GRUPO,
                                    MAPA2DIST.PORCENTAGEM,
                                    MAPA2DIST.TOTAIS
                                FROM MAPA2DIST
                                INNER JOIN CSOCIOS ON MAPA2DIST.CODSOCIO = CSOCIOS.CODSOCIO
                                INNER JOIN CGRUPOS ON MAPA2DIST.CODGRUPO = CGRUPOS.CODGRUPO
                                WHERE MAPA2DIST.CODMAPA2 = {codigo} AND MAPA2DIST.CODSOCIO = {codsocio}
                            ) AS COMBINADO
                            GROUP BY CODSOCIO, NOME, ADIANTAMENTO,CODGRUPO, GRUPO
                        ) AS FINAL
                        ORDER BY CODGRUPO, ORIGEM;";

                    var totdist = connection.Query<Mapa1DistDTO>(query);

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 ###########################################


                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##########################
                    query = $@"SELECT *
                            FROM (
                              -- MAPA1
                              SELECT 
                                'MAPA1' AS ORIGEM,
                                CODIGO,
                                CODMAPA1 AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                VALOR,
                                PORCENT,
                                FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF
                              FROM MAPA1DISTCCUSTO
                              WHERE CODMAPA1 = {codigo} AND CODSOCIO = {codsocio}

                              UNION ALL

                              -- MAPA2
                              SELECT 
                                'MAPA2' AS ORIGEM,
                                CODIGO,
                                CODMAPA2 AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                VALOR,
                                PORCENT,
                                FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF
                              FROM MAPA2DISTCCUSTO
                              WHERE CODMAPA2 = {codigo} AND CODSOCIO = {codsocio}

                              UNION ALL

                              -- TOTAL por núcleo
                              SELECT 
                                'TOTAL' AS ORIGEM,
                                NULL AS CODIGO,
                                NULL AS CODMAPA,
                                CODSOCIO,
                                CODNUCLEO,
                                NUCLEO,
                                SUM(VALOR) AS VALOR,
                                SUM(PORCENT) AS PORCENT,
                                FORMAT(SUM(VALOR), 'N', 'pt-BR') AS VALORFORMAT,
                                FORMAT(SUM(PORCENT), 'N', 'pt-BR') AS PORCENTF
                              FROM (
                                SELECT CODSOCIO, CODNUCLEO, NUCLEO, VALOR, PORCENT
                                FROM MAPA1DISTCCUSTO
                                WHERE CODMAPA1 = {codigo} AND CODSOCIO = {codsocio}

                                UNION ALL

                                SELECT CODSOCIO, CODNUCLEO, NUCLEO, VALOR, PORCENT
                                FROM MAPA2DISTCCUSTO
                                WHERE CODMAPA2 = {codigo} AND CODSOCIO = {codsocio}
                              ) AS COMBINADO
                              GROUP BY CODSOCIO, CODNUCLEO, NUCLEO
                            ) AS RESULTADO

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
                                WHEN ORIGEM = 'TOTAL' THEN 9
                              END,
                              NUCLEO,
                              CODSOCIO;";

                    var totdistcc = connection.Query<Mapa1DistCCDTO>(query);

                    //############## BUSCA DISTRIBUIÇÃO MAPA1 CENTROS DE CUSTO ##################################




                    var result = new Mapa1Participacoes
                    {
                        MAPA1 = mapa1.FirstOrDefault(),
                        TOTAIS = totais.ToList(),
                        CENTROSCUSTO = totcentroscusto.ToList(),
                        DISTRIB = totdist.ToList(),
                        DISTRIBCC = totdistcc.ToList(),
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

    }
}
