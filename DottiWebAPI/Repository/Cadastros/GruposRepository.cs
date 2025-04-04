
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
    public class GruposRepository : GruposInterface
    {
        private readonly DapperContext _context;

        public GruposRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarGrupos(GruposDTO Grupos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CGrupos set " +
                        "GRUPO = @GRUPO," +
                        "DESCRICAO = @DESCRICAO," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODGRUPO = @CODGRUPO";

                    var tipo = new
                    {
                        CODGRUPO = Grupos.CODGRUPO,
                        GRUPO = Grupos.GRUPO,
                        DESCRICAO = Grupos.DESCRICAO,
                        ATIVO = Grupos.ATIVO,
                        CODUSUARIOALT = Grupos.CODUSUARIOALT,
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

        public ResponseDto CadastrarGrupos(GruposDTO Grupos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CGrupos " +
                        "(GRUPO,DESCRICAO,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@GRUPO,@DESCRICAO,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        GRUPO = Grupos.GRUPO,
                        DESCRICAO = Grupos.DESCRICAO,
                        ATIVO = Grupos.ATIVO,
                        CODUSUARIOCAD = Grupos.CODUSUARIOCAD,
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

        public ResponseDto DeletarGrupos(int codgrupo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CGrupos where codgrupo = {codgrupo}";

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

        public ResponseDtoWithData<GruposDTO> GetAllGrupos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CGrupos " +
                        "order by CGrupos.codgrupo";

                    var result = connection.Query<GruposDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<GruposDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<GruposDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
