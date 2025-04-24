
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
    public class NucleosRepository : NucleosInterface
    {
        private readonly DapperContext _context;

        public NucleosRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarNucleos(NucleosDTO Nucleos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CNucleos set " +
                        "NUCLEO = @NUCLEO," +
                        "DESCRICAO = @DESCRICAO," +
                        "ATIVO = @ATIVO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODNUCLEO = @CODNUCLEO";

                    var tipo = new
                    {
                        CODNUCLEO = Nucleos.CODNUCLEO,
                        NUCLEO = Nucleos.NUCLEO,
                        DESCRICAO = Nucleos.DESCRICAO,
                        ATIVO = Nucleos.ATIVO,
                        CODUSUARIOALT = Nucleos.CODUSUARIOALT,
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

        public ResponseDto CadastrarNucleos(NucleosDTO Nucleos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CNucleos " +
                        "(CODNUCLEO,NUCLEO,DESCRICAO,ATIVO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CODNUCLEO,@NUCLEO,@DESCRICAO,@ATIVO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CODNUCLEO = Nucleos.CODNUCLEO,
                        NUCLEO = Nucleos.NUCLEO,
                        DESCRICAO = Nucleos.DESCRICAO,
                        ATIVO = Nucleos.ATIVO,
                        CODUSUARIOCAD = Nucleos.CODUSUARIOCAD,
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

        public ResponseDto DeletarNucleos(int codnucleo)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CNucleos where codnucleo = {codnucleo}";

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

        public ResponseDtoWithData<NucleosDTO> GetAllNucleos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CNucleos " +
                        "order by CNucleos.codnucleo";

                    var result = connection.Query<NucleosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<NucleosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<NucleosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
