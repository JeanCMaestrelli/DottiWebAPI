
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


namespace DottiWebAPI.Repository.Login
{
    public class CdeparaRepository : CdeparaInterface
    {
        private readonly DapperContext _context;
        private readonly IMapper _mapper;

        public CdeparaRepository(DapperContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public ResponseDto AtualizarCdepara(CdeparaDTO Cdepara)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CDEPARA set " +
                        "CODCPJ = @CODCPJ," +
                        "CODGERENCIAL = @CODGERENCIAL," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODDEPARA = @CODDEPARA";

                    var tipo = new
                    {
                        CODDEPARA = Cdepara.CODDEPARA,
                        CODCPJ = Cdepara.CODCPJ,
                        CODGERENCIAL = Cdepara.CODGERENCIAL,
                        ATIVO = Cdepara.ATIVO,
                        CODUSUARIOALT = Cdepara.CODUSUARIOALT,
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

        public ResponseDto CadastrarCdepara(CdeparaDTO Cdepara)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CDEPARA " +
                        "(CODCPJ,CODGERENCIAL,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CODCPJ,@CODGERENCIAL,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CODCPJ = Cdepara.CODCPJ,
                        CODGERENCIAL = Cdepara.CODGERENCIAL,
                        ATIVO = Cdepara.ATIVO,
                        CODUSUARIOCAD = Cdepara.CODUSUARIOCAD,
                        DTCRIACAO = DateTime.Now,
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

        public ResponseDto DeletarCdepara(int codcdepara)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CDEPARA where CODDEPARA = {codcdepara}";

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

        public ResponseDtoWithData<CdeparaDTO> GetAllCdepara()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select cdepara.*," +
                        $"ccpj.CPJ," +
                        $"ccpj.descricao as DESCCPJ," +
                        $"cgerencial.CGERENCIAL," +
                        $"cgerencial.descricao as DESCGER " +
                        $"from cdepara " +
                        $"inner join ccpj on " +
                        $"cdepara.codcpj = ccpj.codcpj " +
                        $"inner join cgerencial on " +
                        $"cdepara.codgerencial = cgerencial.codgerencial " +
                        $"order by cdepara.coddepara";

                    var result = connection.Query<CdeparaDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<CdeparaDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<CdeparaDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDto SincronizarContas()
        {

            string query = "SELECT * FROM tab_conta order by codigo";

            string erro = "";

            using (var connectionMDB = _context.MariaDBConnection())
            {
                try
                {
                    var result = connectionMDB.Query<CpjMariaDbDTO>(query);

                    var CpjMDB = _mapper.Map<List<CpjDTO>>(result);

                    using (var connectionSQL = _context.CreateConnection())
                    {
                        try 
                        {
                            query = $"select * from CCPJ order by CODCPJ";

                            var CpjSQL = connectionSQL.Query<CpjDTO>(query);

                            if (CpjMDB.Count() > 0)
                            {
                                foreach (var item in CpjMDB)
                                {
                                    var exists = CpjSQL.FirstOrDefault(x => x.CODCPJ == item.CODCPJ);

                                    if (exists != null)
                                    {
                                        if (exists.CPJ != item.CPJ ||
                                            Helper.Normalizar(exists.DESCRICAO).ToUpper() != Helper.Normalizar(item.DESCRICAO).ToUpper())
                                        {

                                            item.CODUSUARIOALT = "1";
                                            item.DTALTERACAO = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");

                                            query = "UPDATE CCPJ SET CPJ = @CPJ, DESCRICAO = @DESCRICAO, " +
                                                "CODUSUARIOALT = @CODUSUARIOALT, DTALTERACAO = @DTALTERACAO " +
                                                "WHERE CODCPJ = @CODCPJ";
                                            var res = connectionSQL.Execute(query, item);
                                        }
                                    }
                                    else
                                    {
                                        try
                                        {
                                            query = "INSERT INTO CCPJ (CODCPJ, CPJ, DESCRICAO, ATIVO, CODUSUARIOCAD, DTCRIACAO) " +
                                                "VALUES (@CODCPJ, @CPJ, @DESCRICAO, @ATIVO, @CODUSUARIOCAD, @DTCRIACAO)";

                                            DateTime A = Convert.ToDateTime(item.DTCRIACAO);

                                            item.DTCRIACAO = A.ToString("yyyy-MM-dd HH:mm:ss");

                                            var res = connectionSQL.Execute(query, item);
                                        }
                                        catch (Exception ex)
                                        {
                                            erro = ex.Message;
                                        }
                                        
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
                        Error=ex.Message,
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
