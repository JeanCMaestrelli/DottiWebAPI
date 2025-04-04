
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
    public class BancosRepository : BancosInterface
    {
        private readonly DapperContext _context;

        public BancosRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarBancos(BancosDTO Bancos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CBancos set " +
                        "BANCO = @BANCO," +
                        "CODFEBRABAN = @CODFEBRABAN," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODBANCO = @CODBANCO";

                    var tipo = new
                    {
                        CODBANCO = Bancos.CODBANCO,
                        BANCO = Bancos.BANCO,
                        CODFEBRABAN = Bancos.CODFEBRABAN,
                        ATIVO = Bancos.ATIVO,
                        CODUSUARIOALT = Bancos.CODUSUARIOALT,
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

        public ResponseDto CadastrarBancos(BancosDTO Bancos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CBancos " +
                        "(BANCO,CODFEBRABAN,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@BANCO,@CODFEBRABAN,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        BANCO = Bancos.BANCO,
                        CODFEBRABAN = Bancos.CODFEBRABAN,
                        ATIVO = Bancos.ATIVO,
                        CODUSUARIOCAD = Bancos.CODUSUARIOCAD,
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

        public ResponseDto DeletarBancos(int codbanco)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CBancos where codbanco = {codbanco}";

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

        public ResponseDtoWithData<BancosDTO> GetAllBancos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CBancos " +
                        "order by CBancos.CODBANCO";

                    var result = connection.Query<BancosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<BancosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<BancosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
