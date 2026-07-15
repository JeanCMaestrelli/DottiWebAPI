using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Services;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Common;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Transactions;


namespace DottiWebAPI.Repository.Login
{

    public class ContasReceberRepository : ContasReceberInterface
    {
        private readonly DapperContext _context;
        private readonly IMapper _mapper;

        public ContasReceberRepository(DapperContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber()
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = @"SELECT 
                    ID,DELETED,EXCLUIRCALCULO,NF,TITULO,
                    FORMAT(EMISSAONF, 'dd/MM/yyyy') AS EMISSAONF,
                    FORMAT(DTLANCAMENTO, 'dd/MM/yyyy') AS DTLANCAMENTO,
                    CLIENTE,
                    FORMAT(DTVENCIMENTO, 'dd/MM/yyyy') AS DTVENCIMENTO,
                    FORMAT(DTBAIXA, 'dd/MM/yyyy') AS DTBAIXA,
                    DOCUMENTO,CONTA_DRE as CONTADRE,COMPLEMENTO,
                    FORMAT(VBRUTO, 'N', 'pt-BR') AS VBRUTO,
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALOR,
                    CENTROCUSTO,PORCCENTROCUSTO,DESCRICAOCC,
                    FORMAT(VALORCC, 'N', 'pt-BR') AS VALORCC,
                    FPAGAMENTO,CANCELADO,MOTIVOCANC,
                    FORMAT(DTCRIACAO, 'dd/MM/yyyy') AS DTCRIACAO,
                    CODUSUARIOCAD 
                    FROM 
                    HCRECEBER 
                    WHERE DELETED = 0 
                    ORDER BY TITULO;";

                    var ContasReceberSQL = connectionSQL.Query<CReceberDTO>(query);

                    return new ResponseDtoWithData<CReceberDTO>
                    {
                        IsOk = true,
                        Data = ContasReceberSQL.ToList()
                    };

                }
                catch (Exception ex)
                {
                    return new ResponseDtoWithData<CReceberDTO>
                    {
                        IsOk = false,
                        Error = ex.Message,
                    };
                }
                finally
                {
                    connectionSQL.Close();
                    connectionSQL.Dispose();
                }
            }
        }

        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber(string datainicial, string datafinal)
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = @"
                SELECT 
                    ID, DELETED, EXCLUIRCALCULO, NF, TITULO,
                    FORMAT(EMISSAONF, 'dd/MM/yyyy') AS EMISSAONF,
                    FORMAT(DTLANCAMENTO, 'dd/MM/yyyy') AS DTLANCAMENTO,
                    CLIENTE,
                    FORMAT(DTVENCIMENTO, 'dd/MM/yyyy') AS DTVENCIMENTO,
                    FORMAT(DTBAIXA, 'dd/MM/yyyy') AS DTBAIXA,
                    DOCUMENTO, CONTA_DRE AS CONTADRE, COMPLEMENTO,
                    FORMAT(VBRUTO, 'N', 'pt-BR') AS VBRUTO,
                    FORMAT(VALOR, 'N', 'pt-BR') AS VALOR,
                    CENTROCUSTO, PORCCENTROCUSTO, DESCRICAOCC,
                    FORMAT(VALORCC, 'N', 'pt-BR') AS VALORCC,
                    FPAGAMENTO, CANCELADO, MOTIVOCANC,
                    FORMAT(DTCRIACAO, 'dd/MM/yyyy') AS DTCRIACAO,
                    CODUSUARIOCAD 
                FROM HCRECEBER
                WHERE DELETED = 0 AND (
                    (EMISSAONF >= @DataInicial AND EMISSAONF < @DataFinal)
                    OR 
                    (DTBAIXA >= @DataInicial AND DTBAIXA < @DataFinal)
                    OR 
                    (EMISSAONF >= @DataInicial AND EMISSAONF < @DataFinal AND (DTBAIXA IS NULL OR DTBAIXA > @DataFinal))) 
                ORDER BY TITULO;";

                    var parametros = new
                    {
                        DataInicial = datainicial,
                        DataFinal = DateTime.Parse(datafinal).AddDays(1).ToString("dd/MM/yyyy")
                    };

                    var ContasReceberSQL = connectionSQL.Query<CReceberDTO>(query, parametros);

                    return new ResponseDtoWithData<CReceberDTO>
                    {
                        IsOk = true,
                        Data = ContasReceberSQL.ToList()
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDtoWithData<CReceberDTO>
                    {
                        IsOk = false,
                        Error = ex.Message
                    };
                }
                finally
                {
                    connectionSQL.Close();
                    connectionSQL.Dispose();
                }
            }
        }

        public ResponseDto SincReceber(string datainicial, string datafinal)
        {
            var dtini = datainicial;
            var dtfina = datafinal;

            datainicial = Convert.ToDateTime(datainicial).ToString("yyyy-MM-dd");
            datafinal = Convert.ToDateTime(datafinal).AddDays(1).ToString("yyyy-MM-dd");

            using (var connectionMDB = _context.MariaDBConnection())
            {
                try
                {
                    var query = $@"SELECT 
                                NF,
                                Titulo,
                                EmissaoNF,
                                Cliente,
                                DataVencimento,
                                DataBaixa,
                                Documento,
                                ContaDre,
                                Complemento,
                                ValorBruto,
                                Valor,
                                CentroDeCusto,
                                PercentCentroDeCusto,
                                DescricaoCC,
                                ValorCC,
                                FormaPagamento,
                                Cancelado,
                                MotivoCancelamento,
                                MIN(Origem) AS Origem
                            FROM (
                                -- Aqui entra seu UNION ALL original
                                SELECT
                                    NF,
                                    `Título` AS Titulo,
                                    DATE_FORMAT(`Emissão NF`, '%d/%m/%Y') AS EmissaoNF,
                                    Cliente,
                                    DATE_FORMAT(`Data Vencimento`, '%d/%m/%Y') AS DataVencimento,
                                    DATE_FORMAT(`Data Baixa`, '%d/%m/%Y') AS DataBaixa,
                                    Documento,
                                    `Conta DRE` AS ContaDre,
                                    Complemento,
                                    `Valor Bruto` AS ValorBruto,
                                    Valor,
                                    `Centro de Custo` AS CentroDeCusto,
                                    `% Centro de Custo` AS PercentCentroDeCusto,
                                    `Descrição CC` AS DescricaoCC,
                                    `Valor CC` AS ValorCC,
                                    `Forma Pagamento` AS FormaPagamento,
                                    Cancelado,
                                    `Motivo Cancelamento` AS MotivoCancelamento,
                                    'Total1' AS Origem
                                FROM vw_contas_a_receber_cpr
                                WHERE `Emissão NF` >= '{datainicial}' AND `Emissão NF` < '{datafinal}'

                                UNION ALL

                                SELECT
                                    NF,
                                    `Título` AS Titulo,
                                    DATE_FORMAT(`Emissão NF`, '%d/%m/%Y') AS EmissaoNF,
                                    Cliente,
                                    DATE_FORMAT(`Data Vencimento`, '%d/%m/%Y') AS DataVencimento,
                                    DATE_FORMAT(`Data Baixa`, '%d/%m/%Y') AS DataBaixa,
                                    Documento,
                                    `Conta DRE` AS ContaDre,
                                    Complemento,
                                    `Valor Bruto` AS ValorBruto,
                                    Valor,
                                    `Centro de Custo` AS CentroDeCusto,
                                    `% Centro de Custo` AS PercentCentroDeCusto,
                                    `Descrição CC` AS DescricaoCC,
                                    `Valor CC` AS ValorCC,
                                    `Forma Pagamento` AS FormaPagamento,
                                    Cancelado,
                                    `Motivo Cancelamento` AS MotivoCancelamento,
                                    'Total2' AS Origem
                                FROM vw_contas_a_receber_cpr
                                WHERE `Data Baixa` >= '{datainicial}' AND `Data Baixa` < '{datafinal}'
                                  AND `Emissão NF` < '{datainicial}'

                                UNION ALL

                                SELECT
                                    NF,
                                    `Título` AS Titulo,
                                    DATE_FORMAT(`Emissão NF`, '%d/%m/%Y') AS EmissaoNF,
                                    Cliente,
                                    DATE_FORMAT(`Data Vencimento`, '%d/%m/%Y') AS DataVencimento,
                                    DATE_FORMAT(`Data Baixa`, '%d/%m/%Y') AS DataBaixa,
                                    Documento,
                                    `Conta DRE` AS ContaDre,
                                    Complemento,
                                    `Valor Bruto` AS ValorBruto,
                                    Valor,
                                    `Centro de Custo` AS CentroDeCusto,
                                    `% Centro de Custo` AS PercentCentroDeCusto,
                                    `Descrição CC` AS DescricaoCC,
                                    `Valor CC` AS ValorCC,
                                    `Forma Pagamento` AS FormaPagamento,
                                    Cancelado,
                                    `Motivo Cancelamento` AS MotivoCancelamento,
                                    'Total3' AS Origem
                                FROM vw_contas_a_receber_cpr
                                WHERE `Emissão NF` >= '{datainicial}' AND `Emissão NF` < '{datafinal}'
                                  AND (`Data Baixa` IS NULL OR `Data Baixa` >= '{datafinal}')
                            ) AS dados
                            GROUP BY
                                NF, Titulo, CentroDeCusto;";

                    var result = connectionMDB.Query<CReceberMdbDTO>(query);

                    var CReceberMDB = _mapper.Map<List<CReceberDTO>>(result);

                    //var achou = CReceberMDB.Where(x => x.NF == "26183").ToList();

                    if (CReceberMDB.Count() == 0)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = "Não foram encontradas contas para as datas informadas.",
                        };
                    }

                    var cc = CReceberMDB.Where(a => a.CENTROCUSTO == null);
                    if(cc.Count() > 0)
                    {
                        var msg = "Existem campos obrigatórios no CPJ que não estão preenchidos: \n\n";

                        foreach(var item in cc)
                        {
                            msg += $"TITULO: {item.TITULO}";
                            msg += $"NF: {item.NF}";
                            msg += $"CENTROCUSTO: {item.CENTROCUSTO}";
                            msg += "\n";
                        }

                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = msg
                        };
                    }

                    var ResCReceberSQL = GetAllContasReceber(dtini, dtfina);

                    if (ResCReceberSQL.IsOk == false)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = ResCReceberSQL.Error,
                        };
                    }

                    var CReceberSQL = ResCReceberSQL.Data.ToList();

                    //var achou2 = CReceberSQL.Where(x => x.NF == "26183").ToList();

                    using (var connectionSQL = _context.CreateConnection())
                    {
                        try
                        {
                            foreach (var item in CReceberMDB)
                            {
                                var exists = CReceberSQL.FirstOrDefault(x => x.TITULO == item.TITULO && x.NF == item.NF && x.CENTROCUSTO == item.CENTROCUSTO);
                                if (exists != null)
                                {
                                    query = @"
                                        UPDATE HCRECEBER
                                        SET
                                            DELETED = 1 
                                        WHERE
                                            TITULO = @TITULO and NF = @NF and CENTROCUSTO = @CENTROCUSTO;";

                                    var res = connectionSQL.Execute(query, exists);
                                }
                                else 
                                { 
                                    continue; 
                                }
                            }

                            foreach (var item in CReceberSQL)
                            {
                                var exists = CReceberMDB.FirstOrDefault(x => x.TITULO == item.TITULO && x.NF == item.NF && x.CENTROCUSTO == item.CENTROCUSTO);
                                if (exists == null)
                                {
                                    query = @"
                                        UPDATE HCRECEBER
                                        SET
                                            DELETED = 1 
                                        WHERE
                                            TITULO = @TITULO and NF = @NF and CENTROCUSTO = @CENTROCUSTO;";

                                    var res = connectionSQL.Execute(query, item) ;
                                    
                                }
                            }

                            foreach (var item in CReceberMDB)
                            {
                                //if(item.NF == "26183")
                                //{
                                //    continue;
                                //}

                                query = @"INSERT INTO HCRECEBER (DELETED,NF,TITULO,EMISSAONF,DTLANCAMENTO,CLIENTE,DTVENCIMENTO,DTBAIXA,
                                    DOCUMENTO,CONTA_DRE,COMPLEMENTO,VBRUTO,VALOR,CENTROCUSTO,PORCCENTROCUSTO,DESCRICAOCC,VALORCC,FPAGAMENTO,
                                    CANCELADO,MOTIVOCANC,DTCRIACAO,CODUSUARIOCAD) 
                                    VALUES 
                                    (@DELETED,@NF,@TITULO,@EMISSAONF,@DTLANCAMENTO,@CLIENTE,@DTVENCIMENTO,@DTBAIXA,@DOCUMENTO,@CONTADRE,
                                    @COMPLEMENTO,@VBRUTO,@VALOR,@CENTROCUSTO,@PORCCENTROCUSTO,@DESCRICAOCC,@VALORCC,@FPAGAMENTO,@CANCELADO,
                                    @MOTIVOCANC,@DTCRIACAO,@CODUSUARIOCAD);";
                                

                                var res2 = connectionSQL.Execute(query, item);

                            }

                        }
                        catch (Exception ex)
                        {
                            return new ResponseDto
                            {
                                IsOk = false,
                                Error = ex.Message,
                            };
                        }
                        finally
                        {
                            connectionSQL.Close();
                            connectionSQL.Dispose();
                        }
                    }

                    return new ResponseDto
                    {
                        IsOk = true
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = ex.Message,
                    };
                }
                finally
                {
                    connectionMDB.Close();
                    connectionMDB.Dispose();
                }
            }
        }

        public ResponseDto ExcluirConta(int ID)
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = @"DELETE FROM HCRECEBER WHERE ID = @ID";

                    var param = new
                    {
                        ID = ID
                    };

                    var res = connectionSQL.Execute(query, param);

                    return new ResponseDto
                    {
                        IsOk = true,
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = ex.Message,
                    };
                }
                finally
                {
                    connectionSQL.Close();
                    connectionSQL.Dispose();
                }
            }
        }

        public ResponseDto SetarContaCalculo(int ID, bool setar)
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = @"UPDATE HCRECEBER SET EXCLUIRCALCULO = @EXCLUIRCALCULO 
                            WHERE ID = @ID";

                    var param = new
                    {
                        ID = ID,
                        EXCLUIRCALCULO = setar
                    };

                    var res = connectionSQL.Execute(query, param);

                    return new ResponseDto
                    {
                        IsOk = true,
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = ex.Message,
                    };
                }
                finally
                {
                    connectionSQL.Close();
                    connectionSQL.Dispose();
                }
            }
        }

        public ResponseDto UpdateContasReceber(CReceberDTO conta)
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var emissaoNf = ParseDate(conta.EMISSAONF);
                    var dtLancamento = ParseDate(conta.DTLANCAMENTO);
                    var dtVencimento = ParseDate(conta.DTVENCIMENTO);
                    var dtBaixa = ParseDate(conta.DTBAIXA);
                    var dtCriacao = ParseDate(conta.DTCRIACAO);

                    var query = @"
                UPDATE HCRECEBER
                SET
                    DELETED = @DELETED,
                    EXCLUIRCALCULO = @EXCLUIRCALCULO,
                    NF = @NF,
                    TITULO = @TITULO,
                    EMISSAONF = @EMISSAONF,
                    DTLANCAMENTO = @DTLANCAMENTO,
                    CLIENTE = @CLIENTE,
                    DTVENCIMENTO = @DTVENCIMENTO,
                    DTBAIXA = @DTBAIXA,
                    DOCUMENTO = @DOCUMENTO,
                    CONTA_DRE = @CONTADRE,
                    COMPLEMENTO = @COMPLEMENTO,
                    VBRUTO = @VBRUTO,
                    VALOR = @VALOR,
                    CENTROCUSTO = @CENTROCUSTO,
                    PORCCENTROCUSTO = @PORCCENTROCUSTO,
                    DESCRICAOCC = @DESCRICAOCC,
                    VALORCC = @VALORCC,
                    FPAGAMENTO = @FPAGAMENTO,
                    CANCELADO = @CANCELADO,
                    MOTIVOCANC = @MOTIVOCANC,
                    DTCRIACAO = @DTCRIACAO,
                    CODUSUARIOCAD = @CODUSUARIOCAD
                WHERE ID = @ID;";

                    var param = new
                    {
                        conta.ID,
                        conta.DELETED,
                        conta.EXCLUIRCALCULO,
                        conta.NF,
                        conta.TITULO,
                        EMISSAONF = emissaoNf,
                        DTLANCAMENTO = dtLancamento,
                        conta.CLIENTE,
                        DTVENCIMENTO = dtVencimento,
                        DTBAIXA = dtBaixa,
                        conta.DOCUMENTO,
                        conta.CONTADRE,
                        conta.COMPLEMENTO,
                        VBRUTO = ParseDecimal(conta.VBRUTO),
                        VALOR = ParseDecimal(conta.VALOR),
                        conta.CENTROCUSTO,
                        PORCCENTROCUSTO = conta.PORCCENTROCUSTO,
                        conta.DESCRICAOCC,
                        VALORCC = ParseDecimal(conta.VALORCC),
                        conta.FPAGAMENTO,
                        conta.CANCELADO,
                        conta.MOTIVOCANC,
                        DTCRIACAO = dtCriacao,
                        conta.CODUSUARIOCAD
                    };

                    var res = connectionSQL.Execute(query, param);

                    if (res == 0)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = "Registro não encontrado para atualização."
                        };
                    }

                    return new ResponseDto
                    {
                        IsOk = true
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = ex.Message
                    };
                }
                finally
                {
                    connectionSQL.Close();
                    connectionSQL.Dispose();
                }
            }
        }

        private static DateTime? ParseDate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (DateTime.TryParseExact(
                value,
                "dd/MM/yyyy",
                new CultureInfo("pt-BR"),
                DateTimeStyles.None,
                out var result))
            {
                return result;
            }

            if (DateTime.TryParse(value, out result))
            {
                return result;
            }

            return null;
        }

        private static decimal? ParseDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (decimal.TryParse(value, NumberStyles.Any, new CultureInfo("pt-BR"), out var ptBr))
            {
                return ptBr;
            }

            var normalized = value.Replace(".", "").Replace(",", ".");
            if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var invariant))
            {
                return invariant;
            }

            return null;
        }
    }
}
