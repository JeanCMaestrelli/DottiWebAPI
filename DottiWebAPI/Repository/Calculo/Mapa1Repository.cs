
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

        public Mapa1Repository(DapperContext context, ContasReceberInterface ContasReceber, RendimentosInterface ReceitasFinanceiras,ContasPagarInterface contasPagar, OutrasReceitasInterface IOutrasReceita)
        {
            _context = context;
            _IContasReceber = ContasReceber;
            _IReceitasFinanceiras = ReceitasFinanceiras;
            _IContasPagar = contasPagar;
            _IOutrasReceitas = IOutrasReceita;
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
                        CODIGO = (totdist.Count()+1),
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

                    var fechados = Helper.DLookup<Mapa1DTO>("MAPA1",
                        $"DTINICIAL >= '{Mapa1.DTINICIAL}' and " +
                        $"DTFINAL < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}'");

                    foreach(var x in fechados)
                    {
                        if(x.FECHADO)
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

                    var lstImpostos = connection.Query<ImpostosDTO>(QueryImpostos());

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

                        var CalcReceitaTotal = lstReceitaTotal.Sum(x => Convert.ToDecimal(x.VALORCC,CultureInfo.InvariantCulture));

                        var CentrosCustoReceitaTotal = lstReceitaTotal.Where(x => x.CENTROCUSTO != "13").GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.1",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC,CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round( (g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaTotal, 14),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();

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

                        // ****************** CALCULO REPASSE ***********************

                        decimal VRepasse = 0;
                        decimal tribret = 0;
                        var itemEspecifico = CentrosCustoReceitaTotal.FirstOrDefault(c => c.CODNUCLEO == "1");
                        if (itemEspecifico != null && CentrosCustoRepasse.Count() > 0)
                        {
                            foreach(var item in CentrosCustoRepasse)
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

                        var OutrasReceitas = _IOutrasReceitas.GetAllOutrasReceitas(Mapa1.DTINICIAL, Mapa1.DTFINAL);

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
                                            TOTAIS = Decimal.Round(Convert.ToDecimal(rec.VALOR.Replace(".", "").Replace(",", "."), CultureInfo.InvariantCulture),14),
                                        };

                                        var rot = connection.Execute(insertTotais, totais);

                                        var otrCC = new Mapa1CentroCustoDTO
                                        {
                                            CODMAPA1 = CodNovoMapa,
                                            CGERENCIAL = rec.CGERENCIAL,
                                            CODNUCLEO = rec.CODNUCLEO,
                                            NUCLEO = rec.NUCLEO ?? "SEM DESCRIÇÃO",
                                            VALOR = Convert.ToDecimal(rec.VALOR.Replace(".","").Replace(",","."),CultureInfo.InvariantCulture),  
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
                            TOTAIS = 0//CalcReceitaTotal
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

                        var lstReceitaBloqueada = Helper.DLookup<CReceberDTO>("HCRECEBER",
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

                        var lstReceitaLiberada = Helper.DLookup<CReceberDTO>("HCRECEBER",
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



                        //############## CALCULO BASE IMPOSTOS ##############################################

                        var TotalBaseCalcImpostos = (CalcReceitaTotal + CalcReceitaLiberada - CalcReceitaBloqueada);
                        var TotalBaseCalcImpostosLiq = (CalcReceitaTotal + CalcReceitaLiberada  + totOutrasReceitas + tribret - CalcReceitaBloqueada - VRepasse);

                        var BaseImpostos = new List<Mapa1CentroCustoDTO>();
                        decimal soma =0;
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

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "2.1",
                            TOTAIS = TotalBaseCalcImpostos
                        };

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, BaseImpostos);

                        var BaseImpostosLiq = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {

                            var ReceitaTotal = CentrosCustoReceitaTotal.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
                            var ReceitaBloqueada = CentrosCustoReceitaBloqueada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                            var ReceitaLiberada = CentrosCustoReceitaLiberada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                            decimal vliqrepasse = 0;
                            decimal porcliqvrepasse = 0;
                            decimal vliqoutrec = 0;

                            foreach (var item in lstOutrasReceitas.Where(x => x.CODNUCLEO == centros.CODNUCLEO))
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

                            porcliqvrepasse = vliqrepasse * (porcliqvrepasse/100);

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

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "2",
                            TOTAIS = TotalBaseCalcImpostosLiq
                        };

                        res = connection.Execute(insertTotais, totais);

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

                                var lstReceitas = _IReceitasFinanceiras.GetAllRendimentos(Mapa1.DTINICIAL, Mapa1.DTFINAL);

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

                            foreach(var cgr in cgerenciais)
                            {
                                var ti = totaisImpostos.Where(x => x.CGERENCIAL == cgr.Value).Sum(x => x.TOTAIS);
                                totais = new Mapa1TotaisDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = $"{cgr.Value}.1",
                                    TOTAIS = ti,
                                    PARTIC = decimal.Round( ((ti*100)/TotalBaseCalcImpostosLiq) , 14)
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
                                //PORCENT = decimal.Round((decimal.Round((totImpostosCCusto - somaImpostos), 2)*100) / totReceitaLiquida,2),
                                VALOR = decimal.Round( (totImpostosCCusto - somaImpostos),14 ),
                            };

                            totaisRecLiqCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisRecLiqCCusto);

                        //###################################################################################

                        //############## CALCULO CUSTO TOTAL ##############################################

                        var lstContasPagar = Helper.DLookup<CPagarDTO>("HCPAGAR",
                            $"DELETED = 0 AND CANCELADO = 'NÃO' AND EXCLUIRCALCULO = 0 AND " +
                            $"(DTVENCIMENTO >= '{Mapa1.DTINICIAL}' AND DTVENCIMENTO < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $";");


                        //############## GERA RELAÇÃO ENTRE MAPA E CONTAS A PAGAR ################

                        var qryrel = "INSERT INTO RMAPACPAGAR (IDMAPA, IDCPAGAR) VALUES (@IDMAPA, @IDCPAGAR)";
                        var parametros = lstContasPagar.Select(c => new { IDMAPA = _CodNovoMapa, IDCPAGAR = c.ID });
                        connection.Execute(qryrel, parametros);

                        //################################################################

                        var totContasPagar = lstContasPagar.Sum(x => Convert.ToDecimal(x.VBRUTO,CultureInfo.InvariantCulture));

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

                            totOutrasReceitas = 0;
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
                                }

                                for (var i = 0; i < receita.Count(); i++)
                                {
                                    totOutrasReceitas += Convert.ToDecimal(receita[i].VALOR);
                                }
                            }
                        }

                        res = connection.Execute(insertQuery, totaisCustoTotCCusto);

                        //*********************

                        totContasPagar = totContasPagar + totOutrasReceitas;
                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "4",
                            IMPOSTO = "0",
                            PARTIC = (totContasPagar / CalcReceitaTotal) * 100,
                            TOTAIS = totContasPagar
                        };

                        totaisCustoTotCCusto = new List<Mapa1CentroCustoDTO>();

                        foreach (var centros in CentrosCusto)
                        {
                            foreach (var bimp in BaseImpostosLiq.Where(x => x.CODNUCLEO == centros.CODNUCLEO).ToList())
                            {
                                var vrat = decimal.Round(totContasPagar * (bimp.PORCENT / 100), 14);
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
                                VALOR = (resLiq * perc),
                            };

                            totfundo33CCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totfundo33CCusto);
                        //###################################################################################

                        //############## DISTRIBUIÇÃO SOCIOS ##########################################

                        var lstSocios = Helper.DLookup<ParticipacaoViewDTO>(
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

                        foreach ( var socios in lstSocios)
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

                        var lstFundoCusteio = Helper.DLookup<FundosReservaDTO>("CFUNDOSRESERVA",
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

                                var calculo = new Mapa1CentroCustoDTO
                                {
                                    CODMAPA1 = CodNovoMapa,
                                    CGERENCIAL = "8",
                                    CODNUCLEO = centros.CODNUCLEO,
                                    NUCLEO = centros.NUCLEO ?? "SEM DESCRIÇÃO",
                                    VALOR = (resLiq - custo) * (porcent / 100),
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
                                VALOR = (resLiq - fundo33 - fundoCusteio),
                            };

                            totFundoCusteioCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totFundoCusteioCCusto);
                        //###################################################################################

                        //############## MAPA 2 #############################################################

                        lstSocios = Helper.DLookup<ParticipacaoViewDTO>(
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
                        .GroupBy(item => new { item.CODSOCIO,item.CODGRUPO, item.NOME })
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
                                    VALOR = (( nucleosocio == null ? 0 : nucleosocio.VALOR) * (a.PORCENTAGEM / 100)),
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

        public string QueryImpostos()
        {
           string query = @"SELECT CIMPOSTOS.CODIMPOSTO,
                                CIMPOSTOS.DESCRICAO,
                                CIMPOSTOS.ALIQUOTA,
                                CIMPOSTOS.CGERENCIAL,
                                CIMPOSTOS.RECEITAS,
                                CIMPOSTOS.REPASSE,
                                CGERENCIAL.DESCRICAO AS DESCGER,
                                CIMPOSTOS.CODUSUARIOCAD,
                                CIMPOSTOS.DTCRIACAO,
                                CIMPOSTOS.CODUSUARIOALT,
                                CIMPOSTOS.DTALTERACAO
                                FROM CIMPOSTOS
                                LEFT JOIN CGERENCIAL ON
                                CIMPOSTOS.CGERENCIAL = CGERENCIAL.CGERENCIAL
                                WHERE NOT CIMPOSTOS.CGERENCIAL IS NULL
                                ORDER BY CIMPOSTOS.CGERENCIAL;";
            return query;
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

                    query = $"delete MAPA2DIST where CODMAPA1 = {codigo}";
                    result = connection.Execute(query);

                    query = $"delete MAPA2DISTCCUSTO where CODMAPA1 = {codigo}";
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


    }
}
