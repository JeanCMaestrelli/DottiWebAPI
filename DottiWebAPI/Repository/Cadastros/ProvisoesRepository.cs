using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class ProvisoesRepository : ProvisoesInterface
    {
        private readonly DapperContext _context;
        public ProvisoesRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarProvisoes(ProvisoesDTO provisoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CPROVISOESVALORES set " +
                        "MOTIVO = @MOTIVO," +
                        "VALOR = @VALOR," +
                        "PERCENTUAL = @PERCENTUAL," +
                        "DATA = @DATA," +
                        "DTALTERACAO = @DTALTERACAO," +
                        "CODUSUARIOALT =  @CODUSUARIOALT " +
                        "where  CODPROVISAO = @CODPROVISAO";

                    var tipo = new
                    {
                        CODPROVISAO = provisoes.CODPROVISAO,
                        MOTIVO = provisoes.MOTIVO,
                        VALOR = provisoes.VALOR.Replace(".","").Replace(",","."),
                        PERCENTUAL = provisoes.PERCENTUAL.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(provisoes.DATA),
                        CODUSUARIOALT = provisoes.CODUSUARIOALT,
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

        public ResponseDto CadastrarProvisoes(ProvisoesDTO provisoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CPROVISOESVALORES " +
                        "(MOTIVO,VALOR,PERCENTUAL,DATA,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@MOTIVO,@VALOR,@PERCENTUAL,@DATA,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        MOTIVO = provisoes.MOTIVO,
                        VALOR = provisoes.VALOR.Replace(".", "").Replace(",", "."),
                        PERCENTUAL = provisoes.PERCENTUAL.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(provisoes.DATA),
                        CODUSUARIOCAD = provisoes.CODUSUARIOCAD,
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

        public ResponseDto DeletarProvisoes(int codprovisao)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CPROVISOESVALORES where CODPROVISAO = {codprovisao}";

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

        public ResponseDtoWithData<ProvisoesDTO> GetAllProvisoes()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CODPROVISAO, MOTIVO, " +
                        $"FORMAT(VALOR, 'N', 'pt-BR') AS VALOR, " +
                        $"FORMAT(PERCENTUAL, 'N', 'pt-BR') AS PERCENTUAL, " +
                        $"FORMAT(DATA,'dd/MM/yyyy') as DATA, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO  " +
                        $"from CPROVISOESVALORES " +
                        "order by CODPROVISAO";

                    var result = connection.Query<ProvisoesDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<ProvisoesDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<ProvisoesDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<ProvisoesDTO> GetAllProvisoes(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CODPROVISAO, MOTIVO, " +
                        $"FORMAT(VALOR, 'N', 'pt-BR') AS VALOR, " +
                        $"FORMAT(PERCENTUAL, 'N', 'pt-BR') AS PERCENTUAL, " +
                        $"FORMAT(DATA,'dd/MM/yyyy') as DATA, " +
                        $"CODUSUARIOCAD, DTCRIACAO, CODUSUARIOALT, DTALTERACAO  " +
                        $"from CPROVISOESVALORES " +
                        $"WHERE (DATA BETWEEN '{datainicial}' AND '{datafinal}') " +
                        "order by CODPROVISAO";

                    var result = connection.Query<ProvisoesDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<ProvisoesDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<ProvisoesDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
