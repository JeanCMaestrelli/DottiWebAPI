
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

        public ResponseDto SincPagar(string dtlancamento, string dtvencimento)
        {
            //dtlancamento = Convert.ToDateTime(dtlancamento).ToString("yyyy-MM-dd");
            //dtvencimento = Convert.ToDateTime(dtvencimento).ToString("yyyy-MM-dd");

            using (var connectionMDB = _context.MariaDBConnection())
            {
                try
                {
                    string query = @$"SELECT 
                    Titulo,
                    `Data Lançamento` AS DataLancamento,
                    `Data Vencimento` AS DataVencimento,
                    `Data Baixa` AS DataBaixa,
                    Fornecedor,
                    Documento,
                    `Conta DRE` AS ContaDre,
                    Complemento,
                    `Valor Bruto` AS ValorBruto,
                    `Forma Pagamento` AS FormaPagamento,
                    Cancelado,
                    `Motivo Cancelamento` AS MotivoCancelamento 
                    FROM vw_contas_a_pagar_cpr 
                    WHERE `Data Vencimento` between '{Convert.ToDateTime(dtlancamento).ToString("yyyy-MM-dd")}' AND '{Convert.ToDateTime(dtvencimento).ToString("yyyy-MM-dd")}' 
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
                            query = $"SELECT * from HCPAGAR " +
                                $"WHERE DELETED = 0 AND " +
                                $"DTVENCIMENTO between '{dtlancamento}' AND '{dtvencimento}' " +
                                $"ORDER BY TITULO";

                            var ContasPagarSQL = connectionSQL.Query<CPagarDTO>(query);

                            if (CpagarMDB.Count() > 0)
                            {
                                foreach (var item in CpagarMDB)
                                {
                                    var exists = ContasPagarSQL.FirstOrDefault(x => x.TITULO == item.TITULO);
                                    if (exists != null)
                                    {
                                        query = @"
                                            UPDATE HCPAGAR
                                            SET
                                                DELETED = 1 
                                            WHERE
                                                ID = @ID;";

                                        var res2 = connectionSQL.Execute(query, exists);

                                        query = @"INSERT INTO HCPAGAR (TITULO,DTLANCAMENTO,DTVENCIMENTO,DTBAIXA,FORNECEDOR,DOCUMENTO,CONTA_DRE,
                                            COMPLEMENTO,VBRUTO,FPAGAMENTO,CANCELADO,MOTIVOCANC,DELETED,CODUSUARIOCAD,DTCRIACAO) 
                                            VALUES 
                                            (@TITULO,@DTLANCAMENTO,@DTVENCIMENTO,@DTBAIXA,@FORNECEDOR,@DOCUMENTO,@CONTADRE,@COMPLEMENTO,@VBRUTO,
                                            @FPAGAMENTO,@CANCELADO,@MOTIVOCANC,@DELETED,@CODUSUARIOCAD,@DTCRIACAO
                                        );";

                                        var res = connectionSQL.Execute(query, item);
                                    }
                                    else
                                    {

                                        query = @"INSERT INTO HCPAGAR (TITULO,DTLANCAMENTO,DTVENCIMENTO,DTBAIXA,FORNECEDOR,DOCUMENTO,CONTA_DRE,
                                            COMPLEMENTO,VBRUTO,FPAGAMENTO,CANCELADO,MOTIVOCANC,DELETED,CODUSUARIOCAD,DTCRIACAO) 
                                            VALUES 
                                            (@TITULO,@DTLANCAMENTO,@DTVENCIMENTO,@DTBAIXA,@FORNECEDOR,@DOCUMENTO,@CONTADRE,@COMPLEMENTO,@VBRUTO,
                                            @FPAGAMENTO,@CANCELADO,@MOTIVOCANC,@DELETED,@CODUSUARIOCAD,@DTCRIACAO
                                        );";

                                        var res2 = connectionSQL.Execute(query, item);
                                    }
                                }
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
