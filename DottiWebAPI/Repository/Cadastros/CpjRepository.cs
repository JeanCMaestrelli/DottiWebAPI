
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
    public class CpjRepository : CpjInterface
    {
        private readonly DapperContext _context;

        public CpjRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarCpj(CpjDTO Cpj)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CCPJ set " +
                        "CPJ = @CPJ," +
                        "DESCRICAO = @DESCRICAO," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODCPJ = @CODCPJ";

                    var tipo = new
                    {
                        CODCPJ = Cpj.CODCPJ,
                        CPJ = Cpj.CPJ,
                        DESCRICAO = Cpj.DESCRICAO,
                        ATIVO = Cpj.ATIVO,
                        CODUSUARIOALT = Cpj.CODUSUARIOALT,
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

        public ResponseDto CadastrarCpj(CpjDTO Cpj)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CCPJ " +
                        "(CPJ,DESCRICAO,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CPJ,@DESCRICAO,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CPJ = Cpj.CPJ,
                        DESCRICAO = Cpj.DESCRICAO,
                        ATIVO = Cpj.ATIVO,
                        CODUSUARIOCAD = Cpj.CODUSUARIOCAD,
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

        public ResponseDto DeletarCpj(int codcpj)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CCPJ where codcpj = {codcpj}";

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

        public ResponseDtoWithData<CpjDTO> GetAllCpj()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CCPJ " +
                        "order by CCPJ.codcpj";

                    var result = connection.Query<CpjDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<CpjDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<CpjDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
