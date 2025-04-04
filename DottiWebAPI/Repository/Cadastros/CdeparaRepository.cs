
using System.Data;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Context;
using Dapper;
using System.Collections.Generic;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;


namespace DottiWebAPI.Repository.Login
{
    public class CdeparaRepository : CdeparaInterface
    {
        private readonly DapperContext _context;

        public CdeparaRepository(DapperContext context)
        {
            _context = context;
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
    }
}
