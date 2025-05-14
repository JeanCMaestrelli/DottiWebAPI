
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
using System.Security.Policy;


namespace DottiWebAPI.Repository.Login
{
    public class Mapa1Repository : Mapa1Interface
    {
        private readonly DapperContext _context;
        private readonly ContasReceberInterface _IContasReceber;
        private readonly RendimentosInterface _IReceitasFinanceiras;
        private readonly ContasPagarInterface _IContasPagar;

        public Mapa1Repository(DapperContext context, ContasReceberInterface ContasReceber, RendimentosInterface ReceitasFinanceiras,ContasPagarInterface contasPagar)
        {
            _context = context;
            _IContasReceber = ContasReceber;
            _IReceitasFinanceiras = ReceitasFinanceiras;
            _IContasPagar = contasPagar;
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
            //string erro = "";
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

                    var lstImpostos = connection.Query<ImpostosDTO>(QueryImpostos());

                    var contas = _IContasReceber.DLookup<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and CANCELADO = 'NÃO' and " +
                        $"EMISSAONF >= '{Mapa1.DTINICIAL}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}'");

                    if (contas.Count() > 0) 
                    {
                        var lstContasReceber = contas;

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
                            PORCENT = Decimal.Round( (g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaTotal, 2),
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
                           PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaTotal, 2),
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

                        var lstReceitaBloqueada = _IContasReceber.DLookup<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and CANCELADO = 'NÃO' and " +
                        $"(EMISSAONF >= '{Mapa1.DTINICIAL}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') and " +
                        $"(DTBAIXA IS NULL OR DTBAIXA > '{Mapa1.DTFINAL}');");

                        var CalcReceitaBloqueada = lstReceitaBloqueada.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                        var CentrosCustoReceitaBloqueada = lstReceitaBloqueada.Where(x => x.CENTROCUSTO != "13").GroupBy(x => x.CENTROCUSTO)
                        .Select(g => new Mapa1CentroCustoDTO
                        {
                            CODMAPA1 = CodNovoMapa,
                            CGERENCIAL = "1.2",
                            CODNUCLEO = g.Key,
                            NUCLEO = g.FirstOrDefault()?.DESCRICAOCC ?? "SEM DESCRIÇÃO",
                            VALOR = g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)),
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaBloqueada, 2),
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

                        var lstReceitaLiberada = _IContasReceber.DLookup<CReceberDTO>("HCRECEBER",
                            $"DELETED = 0 and CANCELADO = 'NÃO' and " +
                            $"(DTBAIXA >= '{Mapa1.DTINICIAL}' AND DTBAIXA < '{Convert.ToDateTime(Mapa1.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $"AND EMISSAONF < '{Mapa1.DTINICIAL}'" +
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
                            PORCENT = Decimal.Round((g.Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture)) * 100) / CalcReceitaLiberada, 2),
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

                        var CentrosCusto = lstContasReceber.Where(x => x.CENTROCUSTO != "13").OrderBy(x => x.CENTROCUSTO).GroupBy(x => x.CENTROCUSTO)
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
                            var ReceitaTotal = CentrosCustoReceitaTotal.Where(x => x.CODNUCLEO == centros.CODNUCLEO).Sum(x => Convert.ToDecimal(x.VALOR, CultureInfo.InvariantCulture));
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

                        TotalBaseCalcImpostos = TotalBaseCalcImpostos + tribret - VRepasse;

                        var totReceitaLiquida = decimal.Round(TotalBaseCalcImpostos,2) - totaisImpostos.Sum(x => x.TOTAIS);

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
                                //PORCENT = decimal.Round((decimal.Round((totImpostosCCusto - somaImpostos), 2)*100) / totReceitaLiquida,2),
                                VALOR = decimal.Round( (totImpostosCCusto - somaImpostos),2 ),
                            };

                            totaisRecLiqCCusto.Add(calculo);
                        }

                        res = connection.Execute(insertTotais, totais);

                        res = connection.Execute(insertQuery, totaisRecLiqCCusto);

                        //###################################################################################

                        //############## CALCULO CUSTO TOTAL ##############################################

                        var lstContasPagar = _IContasPagar.GetAllContasPagar(Mapa1.DTINICIAL, Mapa1.DTFINAL);




                        //###################################################################################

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
