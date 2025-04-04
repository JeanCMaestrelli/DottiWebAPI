using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class AdiantamentosRepository : AdiantamentosInterface
    {
        private readonly DapperContext _context;
        public AdiantamentosRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarAdiantamentos(AdiantamentosDTO Adiantamentos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CAdiantamentos set " +
                        "CODSOCIO = @CODSOCIO," +
                        "MOTIVO = @MOTIVO," +
                        "VALOR = @VALOR," +
                        "DATA = @DATA," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO = @DTALTERACAO " +
                        "where  CODADIANTAMENTO = @CODADIANTAMENTO";

                    var tipo = new
                    {
                        CODADIANTAMENTO = Adiantamentos.CODADIANTAMENTO,
                        CODSOCIO = Adiantamentos.CODSOCIO,
                        MOTIVO = Adiantamentos.MOTIVO,
                        VALOR = Adiantamentos.VALOR.Replace(".","").Replace(",","."),
                        DATA = Convert.ToDateTime(Adiantamentos.DATA),
                        CODUSUARIOALT = Adiantamentos.CODUSUARIOALT,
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

        public ResponseDto CadastrarAdiantamentos(AdiantamentosDTO Adiantamentos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CAdiantamentos " +
                        "(CODSOCIO,MOTIVO,VALOR,DATA,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CODSOCIO,@MOTIVO,@VALOR,@DATA,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CODSOCIO = Adiantamentos.CODSOCIO,
                        MOTIVO = Adiantamentos.MOTIVO,
                        VALOR = Adiantamentos.VALOR.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(Adiantamentos.DATA),
                        CODUSUARIOCAD = Adiantamentos.CODUSUARIOCAD,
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

        public ResponseDto DeletarAdiantamentos(int codadiantamento)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CAdiantamentos where CODADIANTAMENTO = {codadiantamento}";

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

        public ResponseDtoWithData<AdiantamentosDTO> GetAllAdiantamentos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select " +
                        $"CAdiantamentos.CODADIANTAMENTO, " +
                        $"CAdiantamentos.CODSOCIO, " +
                        $"CSOCIOS.NOME," +
                        $"FORMAT(CAdiantamentos.VALOR, 'N', 'pt-BR') AS VALOR, " +
                        $"FORMAT(CAdiantamentos.DATA, 'dd/MM/yyyy') as DATA, " +
                        $"CAdiantamentos.MOTIVO, " +
                        $"CAdiantamentos.CODUSUARIOCAD, " +
                        $"CAdiantamentos.DTCRIACAO, " +
                        $"CAdiantamentos.CODUSUARIOALT, " +
                        $"CAdiantamentos.DTALTERACAO  " +
                        $"from CAdiantamentos " +
                        $"INNER JOIN CSOCIOS " +
                        $"ON CAdiantamentos.CODSOCIO = CSOCIOS.CODSOCIO " +
                        "order by CAdiantamentos.CODADIANTAMENTO";

                    var result = connection.Query<AdiantamentosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<AdiantamentosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<AdiantamentosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
