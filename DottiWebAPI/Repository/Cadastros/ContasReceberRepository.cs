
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
                    ID,DELETED,NF,TITULO,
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

        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber(string datainicial,string datafinal)
        {
            using (var connectionSQL = _context.CreateConnection())
            {
                try
                {
                    var query = $@"SELECT 
                    ID,DELETED,NF,TITULO,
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
                    WHERE DELETED = 0 AND 
                    (EMISSAONF BETWEEN '{datainicial}' AND '{datafinal}') OR 
                    (DTBAIXA BETWEEN '{datainicial}' AND '{datafinal}')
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

        public ResponseDto SincReceber(string dtlancamento, string dtvencimento)
        {
            //dtlancamento = Convert.ToDateTime(dtlancamento).ToString("yyyy-MM-dd");
            //dtvencimento = Convert.ToDateTime(dtvencimento).ToString("yyyy-MM-dd");

            using (var connectionMDB = _context.MariaDBConnection())
            {
                try
                {
                    string query = @$"SELECT  
                                    NF,
                                    `Título` AS Titulo,
                                    DATE_FORMAT(`Emissão NF`, '%d/%m/%Y') AS EmissaoNF,
                                    DATE_FORMAT(`Data Lançamento`, '%d/%m/%Y') AS DataLancamento,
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
                                    `Motivo Cancelamento` AS MotivoCancelamento
                                FROM vw_contas_a_receber_cpr  
                                WHERE 
                                (`Emissão NF` BETWEEN '{Convert.ToDateTime(dtlancamento).ToString("yyyy-MM-dd")}' AND '{Convert.ToDateTime(dtvencimento).ToString("yyyy-MM-dd")}')  
                                OR 
                                (`Data Baixa` BETWEEN '{Convert.ToDateTime(dtlancamento).ToString("yyyy-MM-dd")}' AND '{Convert.ToDateTime(dtvencimento).ToString("yyyy-MM-dd")}') 
                                ORDER BY EmissaoNF;";

                    var result = connectionMDB.Query<CReceberMdbDTO>(query);

                    var CReceberMDB = _mapper.Map<List<CReceberDTO>>(result);

                    if (CReceberMDB.Count() == 0)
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
                            query = $"SELECT * from HCRECEBER " +
                                $"WHERE DELETED = 0 AND " +
                                $"DTVENCIMENTO between '{dtlancamento}' AND '{dtvencimento}' " +
                                $"ORDER BY TITULO";

                            var CReceberSQL = connectionSQL.Query<CReceberDTO>(query);

                            if (CReceberMDB.Count() > 0)
                            {
                                foreach (var item in CReceberMDB)
                                {
                                    var exists = CReceberSQL.FirstOrDefault(x => x.TITULO == item.TITULO && x.CENTROCUSTO == item.CENTROCUSTO);
                                    if (exists != null)
                                    {
                                        query = @"
                                            UPDATE HCRECEBER
                                            SET
                                                DELETED = 1 
                                            WHERE
                                                ID = @ID;";

                                        var res = connectionSQL.Execute(query, exists);
                                    }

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
