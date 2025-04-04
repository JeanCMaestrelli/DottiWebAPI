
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
    public class CGerencialRepository : CGerencialInterface
    {
        private readonly DapperContext _context;

        public CGerencialRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarCGerencial(CGerencialDTO CGerencial)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CGERENCIAL set " +
                        "CGERENCIAL = @CGERENCIAL," +
                        "DESCRICAO = @DESCRICAO," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODGERENCIAL = @CODGERENCIAL";

                    var tipo = new
                    {
                        CODGERENCIAL = CGerencial.CODGERENCIAL,
                        CGERENCIAL = CGerencial.CGERENCIAL,
                        DESCRICAO = CGerencial.DESCRICAO,
                        ATIVO = CGerencial.ATIVO,
                        CODUSUARIOALT = CGerencial.CODUSUARIOALT,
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

        public ResponseDto CadastrarCGerencial(CGerencialDTO CGerencial)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CGERENCIAL " +
                        "(CGERENCIAL,DESCRICAO,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CGERENCIAL,@DESCRICAO,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CGERENCIAL = CGerencial.CGERENCIAL,
                        DESCRICAO = CGerencial.DESCRICAO,
                        ATIVO = CGerencial.ATIVO,
                        CODUSUARIOCAD = CGerencial.CODUSUARIOCAD,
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

        public ResponseDto DeletarCGerencial(int codCGerencial)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CGerencial where codgerencial = {codCGerencial}";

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

        public ResponseDtoWithData<CGerencialDTO> GetAllCGerencial()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CGerencial " +
                        "order by CGerencial.CODGERENCIAL";

                    var result = connection.Query<CGerencialDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<CGerencialDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<CGerencialDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
