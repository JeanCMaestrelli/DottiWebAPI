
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
    public class TiposRepository : TiposInterface
    {
        private readonly DapperContext _context;

        public TiposRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarTipos(TiposDTO Tipos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CTipos set " +
                        "TIPO = @TIPO," +
                        "DESCRICAO = @DESCRICAO," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODTIPO = @CODTIPO";

                    var tipo = new
                    {
                        CODTIPO = Tipos.CODTIPO,
                        TIPO = Tipos.TIPO,
                        DESCRICAO = Tipos.DESCRICAO,
                        ATIVO = Tipos.ATIVO,
                        CODUSUARIOALT = Tipos.CODUSUARIOALT,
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

        public ResponseDto CadastrarTipos(TiposDTO Tipos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CTipos " +
                        "(TIPO,DESCRICAO,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@TIPO,@DESCRICAO,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        TIPO = Tipos.TIPO,
                        DESCRICAO = Tipos.DESCRICAO,
                        ATIVO = Tipos.ATIVO,
                        CODUSUARIOCAD = Tipos.CODUSUARIOCAD,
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

        public ResponseDto DeletarTipos(int codtipo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CTipos where codtipo = {codtipo}";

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

        public ResponseDtoWithData<TiposDTO> GetAllTipos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CTipos " +
                        "order by CTipos.codtipo";

                    var result = connection.Query<TiposDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<TiposDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<TiposDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
