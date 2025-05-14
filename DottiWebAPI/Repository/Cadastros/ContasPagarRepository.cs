
using System.Data;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Context;
using Dapper;
using System.Collections.Generic;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using AutoMapper;
using System.Text;
using DottiWebAPI.Services;
using System.Transactions;
using MySqlX.XDevAPI.Common;
using System.Collections;


namespace DottiWebAPI.Repository.Login
{
    public class ContasPagarRepository : ContasPagarInterface
    {
        private readonly DapperContext _context;
        private readonly IMapper _mapper;

        public ContasPagarRepository(DapperContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar()
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = @"SELECT ID,DELETED,TITULO,
                    FORMAT(DTLANCAMENTO, 'dd/MM/yyyy') AS DTLANCAMENTO,
                    FORMAT(DTVENCIMENTO, 'dd/MM/yyyy') AS DTVENCIMENTO,
                    FORMAT(DTBAIXA, 'dd/MM/yyyy') AS DTBAIXA,
                    FORNECEDOR,DOCUMENTO,CONTA_DRE as CONTADRE,COMPLEMENTO,
                    FORMAT(VBRUTO, 'N', 'pt-BR') AS VBRUTO,
                    FPAGAMENTO,CANCELADO,MOTIVOCANC,
                    FORMAT(DTCRIACAO, 'dd/MM/yyyy') AS DTCRIACAO,
                    CODUSUARIOCAD 
                    FROM HCPAGAR WHERE DELETED = 0 ORDER BY TITULO";

                    var ContasPagarSQL = connectionSQL.Query<CPagarDTO>(query);

                    return new ResponseDtoWithData<CPagarDTO>
                    {
                        IsOk = true,
                        Data = ContasPagarSQL.ToList()
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDtoWithData<CPagarDTO>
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

        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar(string dtinicial, string dtfinal)
        {
            dtinicial = Convert.ToDateTime(dtinicial).ToString("dd/MM/yyyy");
            dtfinal = Convert.ToDateTime(dtfinal).AddDays(1).ToString("dd/MM/yyyy");

            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = $@"SELECT ID,DELETED,TITULO,
                    FORMAT(DTLANCAMENTO, 'dd/MM/yyyy') AS DTLANCAMENTO,
                    FORMAT(DTVENCIMENTO, 'dd/MM/yyyy') AS DTVENCIMENTO,
                    FORMAT(DTBAIXA, 'dd/MM/yyyy') AS DTBAIXA,
                    FORNECEDOR,DOCUMENTO,CONTA_DRE as CONTADRE,COMPLEMENTO,
                    FORMAT(VBRUTO, 'N', 'pt-BR') AS VBRUTO,
                    FPAGAMENTO,CANCELADO,MOTIVOCANC,
                    FORMAT(DTCRIACAO, 'dd/MM/yyyy') AS DTCRIACAO,
                    CODUSUARIOCAD 
                    FROM HCPAGAR WHERE DELETED = 0 AND CANCELADO = 'NÃO' AND 
                    DTBAIXA >='{dtinicial}' AND DTBAIXA < '{dtfinal}' 
                    ORDER BY TITULO";

                    var ContasPagarSQL = connectionSQL.Query<CPagarDTO>(query);

                    return new ResponseDtoWithData<CPagarDTO>
                    {
                        IsOk = true,
                        Data = ContasPagarSQL.ToList()
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDtoWithData<CPagarDTO>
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

        public ResponseDto SincPagar(string dtinicial, string dtfinal)
        {
            dtinicial = Convert.ToDateTime(dtinicial).ToString("yyyy-MM-dd");
            dtfinal = Convert.ToDateTime(dtfinal).AddDays(1).ToString("yyyy-MM-dd");

            using (var connectionMDB = _context.MariaDBConnection())
            {
                try
                {
                    string query = @$"SELECT 
                    Titulo,
                    DATE_FORMAT(`Data Lançamento`, '%d/%m/%Y') AS DataLancamento,
                    DATE_FORMAT(`Data Vencimento`, '%d/%m/%Y') AS DataVencimento,
                    DATE_FORMAT(`Data Baixa`, '%d/%m/%Y') AS DataBaixa,
                    Fornecedor,
                    Documento,
                    `Conta DRE` AS ContaDre,
                    Complemento,
                    `Valor Bruto` AS ValorBruto,
                    `Forma Pagamento` AS FormaPagamento,
                    Cancelado,
                    `Motivo Cancelamento` AS MotivoCancelamento 
                    FROM vw_contas_a_pagar_cpr 
                    WHERE `Data Baixa` >='{dtinicial}' AND `Data Baixa` < '{dtfinal}' 
                    ORDER BY Titulo";

                    var result = connectionMDB.Query<CPagarMdbDTO>(query);

                    var CpagarMDB = _mapper.Map<List<CPagarDTO>>(result);

                    if (CpagarMDB.Count() == 0)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = "Não foram encontradas contas para as datas informadas.",
                        };
                    }


                    using (var connectionSQL = _context.CreateConnection())
                    {
                        try
                        {
                            foreach (var item in CpagarMDB)
                            {
                                query = $"SELECT * from HCRECEBER " +
                                $"WHERE DELETED = 0 AND TITULO = '{item.TITULO}';";

                                var ContasPagarSQL = connectionSQL.Query<CPagarDTO>(query);

                                var exists = ContasPagarSQL.FirstOrDefault(x => x.TITULO == item.TITULO);
                                if (exists != null)
                                {
                                    query = @"
                                    UPDATE HCPAGAR
                                    SET
                                        DELETED = 1 
                                    WHERE
                                        ID = @ID;";

                                    var res = connectionSQL.Execute(query, exists);
                                }
                            }

                            foreach (var item in CpagarMDB)
                            {
                                query = $"SELECT * from HCRECEBER " +
                                $"WHERE DELETED = 0 AND TITULO = '{item.TITULO}';";

                                var ContasPagarSQL = connectionSQL.Query<CPagarDTO>(query);

                                var exists = ContasPagarSQL.FirstOrDefault(x => x.TITULO == item.TITULO);
                                if (exists != null)
                                {
                                    continue;
                                }

                                query = @"INSERT INTO HCPAGAR (TITULO,DTLANCAMENTO,DTVENCIMENTO,DTBAIXA,FORNECEDOR,DOCUMENTO,CONTA_DRE,
                                    COMPLEMENTO,VBRUTO,FPAGAMENTO,CANCELADO,MOTIVOCANC,DELETED,CODUSUARIOCAD,DTCRIACAO) 
                                    VALUES 
                                    (@TITULO,@DTLANCAMENTO,@DTVENCIMENTO,@DTBAIXA,@FORNECEDOR,@DOCUMENTO,@CONTADRE,@COMPLEMENTO,@VBRUTO,
                                    @FPAGAMENTO,@CANCELADO,@MOTIVOCANC,@DELETED,@CODUSUARIOCAD,@DTCRIACAO
                                );";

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

    }
}
