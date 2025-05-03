
using System.Data;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Context;
using Dapper;
using System.Collections.Generic;
using DottiWebAPI.Interfaces.Calculo;
using Microsoft.Data.SqlClient;
using DottiWebAPI.Interfaces.Cadastros;
using System.Runtime.Intrinsics.X86;
using System.Globalization;
using System.Collections;
using Org.BouncyCastle.Asn1.Crmf;
using Mysqlx.Crud;


namespace DottiWebAPI.Repository.Login
{
    public class Mapa1Repository : Mapa1Interface
    {
        private readonly DapperContext _context;
        private readonly ContasReceberInterface _IContasReceber;
        private readonly RendimentosInterface _IReceitasFinanceiras;

        public Mapa1Repository(DapperContext context, ContasReceberInterface ContasReceber, RendimentosInterface ReceitasFinanceiras)
        {
            _context = context;
            _IContasReceber = ContasReceber;
            _IReceitasFinanceiras = ReceitasFinanceiras;
        }
        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO " +
                        $"from MAPA1 " +
                        "order by CODIGO";

                    var result = connection.Query<Mapa1DTO>(query);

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
                    string query = $"select CODIGO, " +
                        $"FORMAT(DTINICIAL, 'dd/MM/yyyy') AS DTINICIAL, " +
                        $"FORMAT(DTFINAL, 'dd/MM/yyyy') AS DTFINAL, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO " +
                        $"from MAPA1 where CODIGO = '{codigo}';";

                    var mapa1 = connection.Query<Mapa1DTO>(query);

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

                    query = $"SELECT *, " +
                        $"FORMAT(VALOR, 'N', 'pt-BR') AS VALORFORMAT," +
                        $"FORMAT(PORCENT, 'N', 'pt-BR') AS PORCENTF " +
                        $"FROM MAPA1CCUSTO " +
                        $"where " +
                        $"CODMAPA1 = {codigo} " +
                        $"order by cgerencial,nucleo;";

                    var totcentroscusto = connection.Query<Mapa1CentroCustoDTO>(query);

                    var result = new Mapa1Participacoes
                    {
                        MAPA1 = mapa1.FirstOrDefault(),
                        TOTAIS = totais.ToList(),
                        CENTROSCUSTO = totcentroscusto.ToList(),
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

        public ResponseDto CadastrarMapa1(Mapa1DTO Mapa1)
        {
            bool ok = true;
            string erro = "";
            var totais = new Mapa1TotaisDTO();

            using var connection = _context.CreateConnection();
            {
                try
                {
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

                    var contas = _IContasReceber.GetAllContasReceber(Mapa1.DTINICIAL, Mapa1.DTFINAL);

                    ok = contas.IsOk;

                    if (contas.IsOk && contas.Data.Count() > 0) 
                    {
                        var lstContasReceber = contas.Data.ToList();

                        //############## CALCULO RECEITA BRUTA ################



                        //################# NOTAS EMITIDAS E BAIXADAS NO MES DE COMPETENCIA #################

                        var lstReceitaTotal = lstContasReceber.Where(x => 
                        Convert.ToDateTime(x.EMISSAONF) >= Convert.ToDateTime(Mapa1.DTINICIAL) &&
                        Convert.ToDateTime(x.EMISSAONF) <= Convert.ToDateTime(Mapa1.DTFINAL) &&
                        Convert.ToDateTime(x.DTBAIXA) >= Convert.ToDateTime(Mapa1.DTINICIAL) &&
                        Convert.ToDateTime(x.DTBAIXA) <= Convert.ToDateTime(Mapa1.DTFINAL) && !String.IsNullOrEmpty(x.DTBAIXA));

                        var CalcReceitaTotal = lstReceitaTotal.Sum(x => Convert.ToDecimal(x.VALOR));

                        var CentrosCustoReceitaTotal = lstReceitaTotal.GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.1",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALOR)),
                            PORCENT = Decimal.Round( (g.Sum(x => Convert.ToDecimal(x.VALOR)) * 100) / CalcReceitaTotal, 2),
                            //Registros = g.ToList() // Lista de registros do grupo
                        }).OrderBy(y => y.CODNUCLEO)
                        .ToList();

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1",
                            TOTAIS = CalcReceitaTotal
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

                        var lstReceitaBloqueada = lstContasReceber.Where(x =>
                        Convert.ToDateTime(x.EMISSAONF) >= Convert.ToDateTime(Mapa1.DTINICIAL) &&
                        Convert.ToDateTime(x.EMISSAONF) <= Convert.ToDateTime(Mapa1.DTFINAL) &&
                        String.IsNullOrEmpty(x.DTBAIXA));

                        var CalcReceitaBloqueada = lstReceitaBloqueada.Sum(x => Convert.ToDecimal(x.VALOR));

                        var CentrosCustoReceitaBloqueada = lstReceitaBloqueada.GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.2",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALOR)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALOR)) * 100) / CalcReceitaBloqueada, 2),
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

                        var lstReceitaLiberada = lstContasReceber.Where(x =>
                        Convert.ToDateTime(x.EMISSAONF) < Convert.ToDateTime(Mapa1.DTINICIAL) &&
                        Convert.ToDateTime(x.DTBAIXA) >= Convert.ToDateTime(Mapa1.DTINICIAL) &&
                        Convert.ToDateTime(x.DTBAIXA) <= Convert.ToDateTime(Mapa1.DTFINAL));

                        var CalcReceitaLiberada = lstReceitaLiberada.Sum(x => Convert.ToDecimal(x.VALOR));

                        var CentrosCustoReceitaLiberada = lstReceitaLiberada.GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.3",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALOR)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALOR)) * 100) / CalcReceitaLiberada, 2),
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

                        var CentrosCusto = lstContasReceber.OrderBy(x => x.CENTROCUSTO).GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new
                        {
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                        })
                        .ToList();

                        var BaseImpostos = new List<Mapa1CentroCustoDTO>();
                        decimal soma =0;
                        foreach (var centros in CentrosCusto)
                        {
                            var ReceitaTotal = CentrosCustoReceitaTotal.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                            var ReceitaBloqueada = CentrosCustoReceitaBloqueada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);
                            var ReceitaLiberada = CentrosCustoReceitaLiberada.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => x.VALOR);

                            var valor = (ReceitaTotal + ReceitaLiberada) - ReceitaBloqueada;
                            var porcent = Decimal.Round((valor / TotalBaseCalcImpostos) * 100, 2);
                            soma += valor;


                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "2",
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
                            CGERENCIAL = "2",
                            TOTAIS = TotalBaseCalcImpostos
                        };

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, BaseImpostos);

                        //###################################################################################



                        //############## CALCULO IMPOSTOS CENTROS CUSTO #####################################

                                var lstImpostos = connection.Query<ImpostosDTO>(QueryImpostos());
                                var totaisImpostos = new List<Mapa1TotaisDTO>();
                                var totaisImpostosCCusto = new List<Mapa1CentroCustoDTO>();

                             //************* CALCULO SOBRE BASE DE IMPOSTOS ***********************

                                var ImpostosAliquotas = lstImpostos.Where(x => x.RECEITAS == false);
                               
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
                                        TOTAIS = decimal.Round(TotalBaseCalcImpostos * aliquota, 2)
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
                                            TOTAIS = decimal.Round(totalReceitasFinanc * aliquota, 2)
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
                                                VALOR = decimal.Round(imp.TOTAIS * (bimp.PORCENT / 100), 2),
                                                PORCENT = bimp.PORCENT
                                            };

                                            totaisImpostosCCusto.Add(calculo);
                                        }
                                    }
                                }

                            //********************************************************************

                            res = connection.Execute(insertTotais, totaisImpostos);

                            res = connection.Execute(insertQuery, totaisImpostosCCusto);

                        //###################################################################################



                        //############## CALCULO RECEITA LIQUIDA ############################################

                        var totaisRecLiqCCusto = new List<Mapa1CentroCustoDTO>();

                        var totReceitaLiquida = TotalBaseCalcImpostos - totaisImpostos.Sum(x => x.TOTAIS);

                        totais = new Mapa1TotaisDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "3",
                            TOTAIS = totReceitaLiquida
                        };

                        foreach (var bimp in CentrosCusto)
                        {
                            var somaImpostos = totaisImpostosCCusto.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                            var totImpostosCCusto = BaseImpostos.Where(x => x.CODNUCLEO == bimp.CODNUCLEO).Sum(x => x.VALOR);

                            var calculo = new Mapa1CentroCustoDTO
                            {
                                CODMAPA1 = CodNovoMapa,
                                CGERENCIAL = "3",
                                CODNUCLEO = bimp.CODNUCLEO,
                                NUCLEO = bimp.NUCLEO ?? "SEM DESCRIÇÃO",
                                VALOR = decimal.Round( (totImpostosCCusto - somaImpostos),2 ),
                            };

                            totaisRecLiqCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisRecLiqCCusto);

                        //###################################################################################

                    }
                    else 
                    {
                        erro += String.IsNullOrEmpty(contas.Error) ? "" : $"{contas.Error}\n" ;
                    }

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
                                CGERENCIAL.DESCRICAO AS DESCGER,
                                CIMPOSTOS.CODUSUARIOCAD,
                                CIMPOSTOS.DTCRIACAO,
                                CIMPOSTOS.CODUSUARIOALT,
                                CIMPOSTOS.DTALTERACAO
                                FROM CIMPOSTOS
                                LEFT JOIN CGERENCIAL ON
                                CIMPOSTOS.CGERENCIAL = CGERENCIAL.CGERENCIAL
                                WHERE CIMPOSTOS.CGERENCIAL LIKE '2%'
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
