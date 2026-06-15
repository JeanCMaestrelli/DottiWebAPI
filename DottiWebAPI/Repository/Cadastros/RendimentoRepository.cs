using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class RendimentoRepository : RendimentosInterface
    {
        private readonly DapperContext _context;
        public RendimentoRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarRendimentos(RendimentosDTO rendimentos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update Crendimentos set " +
                        "CODBANCO = @CODBANCO," +
                        "VALOR = @VALOR," +
                        "DATA = @DATA," +
                        "CODCPJ = @CODCPJ," +
                        "DTALTERACAO = @DTALTERACAO," +
                        "CODUSUARIOALT =  @CODUSUARIOALT " +
                        "where  CODRENDIMENTO = @CODRENDIMENTO";

                    var tipo = new
                    {
                        CODRENDIMENTO = rendimentos.CODRENDIMENTO,
                        CODBANCO = rendimentos.CODBANCO,
                        VALOR = rendimentos.VALOR.Replace(".","").Replace(",","."),
                        DATA = Convert.ToDateTime(rendimentos.DATA),
                        CODCPJ = rendimentos.CODCPJ,
                        CODUSUARIOALT = rendimentos.CODUSUARIOALT,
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

        public ResponseDto CadastrarRendimentos(RendimentosDTO rendimentos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into Crendimentos " +
                        "(CODBANCO,VALOR,DATA,CODCPJ,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@CODBANCO,@VALOR,@DATA,@CODCPJ,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        CODBANCO = rendimentos.CODBANCO,
                        VALOR = rendimentos.VALOR.Replace(".","").Replace(",","."),
                        DATA = Convert.ToDateTime(rendimentos.DATA),
                        CODCPJ = rendimentos.CODCPJ,
                        CODUSUARIOCAD = rendimentos.CODUSUARIOCAD,
                        DTCRIACAO = Convert.ToDateTime(rendimentos.DTCRIACAO),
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

        public ResponseDto DeletarRendimentos(int codrendimento)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CRENDIMENTOS where CODRENDIMENTO = {codrendimento}";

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

        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select " +
                        "CRENDIMENTOS.CODRENDIMENTO, " +
                        "CRENDIMENTOS.CODBANCO, " +
                        "CBANCOS.BANCO," +
                        "FORMAT(CRENDIMENTOS.VALOR, 'N', 'pt-BR') AS VALOR, " +
                        "FORMAT(CRENDIMENTOS.DATA, 'dd/MM/yyyy') as DATA, " +
                        "CRENDIMENTOS.CODCPJ, " +
                        "CCPJ.CPJ, " +
                        "CCPJ.DESCRICAO, " +
                        "CRENDIMENTOS.CODUSUARIOCAD, " +
                        "CRENDIMENTOS.DTCRIACAO, " +
                        "CRENDIMENTOS.CODUSUARIOALT, " +
                        "CRENDIMENTOS.DTALTERACAO  " +
                        "from CRENDIMENTOS " +
                        "INNER JOIN CBANCOS " +
                        "ON CRENDIMENTOS.CODBANCO = CBANCOS.CODBANCO " +
                        "INNER JOIN CCPJ " +
                        "ON CRENDIMENTOS.CODCPJ = CCPJ.CODCPJ " +
                        "order by CRENDIMENTOS.CODRENDIMENTO";

                    var result = connection.Query<RendimentosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentos(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select " +
                        "CRENDIMENTOS.CODRENDIMENTO, " +
                        "CRENDIMENTOS.CODBANCO, " +
                        "CBANCOS.BANCO," +
                        "VALOR, " +
                        "FORMAT(CRENDIMENTOS.DATA, 'dd/MM/yyyy') as DATA, " +
                        "CRENDIMENTOS.CODCPJ, " +
                        "CCPJ.CPJ, " +
                        "CCPJ.DESCRICAO, " +
                        "CRENDIMENTOS.CODUSUARIOCAD, " +
                        "CRENDIMENTOS.DTCRIACAO, " +
                        "CRENDIMENTOS.CODUSUARIOALT, " +
                        "CRENDIMENTOS.DTALTERACAO  " +
                        "from CRENDIMENTOS " +
                        "INNER JOIN CBANCOS " +
                        "ON CRENDIMENTOS.CODBANCO = CBANCOS.CODBANCO " +
                        "INNER JOIN CCPJ " +
                        "ON CRENDIMENTOS.CODCPJ = CCPJ.CODCPJ " +
                        $"WHERE (DATA BETWEEN '{datainicial}' AND '{datafinal}') " +
                        "order by CRENDIMENTOS.CODRENDIMENTO";

                    var result = connection.Query<RendimentosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentosLegado(string datainicial, string datafinal)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = "select " +
                        "CRENDIMENTOS.CODRENDIMENTO, " +
                        "CRENDIMENTOS.CODBANCO, " +
                        "CBANCOS.BANCO," +
                        "VALOR, " +
                        "FORMAT(CRENDIMENTOS.DATA, 'dd/MM/yyyy') as DATA, " +
                        "CRENDIMENTOS.CODCPJ, " +
                        "CCPJ.CPJ, " +
                        "CCPJ.DESCRICAO, " +
                        "CRENDIMENTOS.CODUSUARIOCAD, " +
                        "CRENDIMENTOS.DTCRIACAO, " +
                        "CRENDIMENTOS.CODUSUARIOALT, " +
                        "CRENDIMENTOS.DTALTERACAO  " +
                        "from CRENDIMENTOS " +
                        "INNER JOIN CBANCOS " +
                        "ON CRENDIMENTOS.CODBANCO = CBANCOS.CODBANCO " +
                        "INNER JOIN CCPJ " +
                        "ON CRENDIMENTOS.CODCPJ = CCPJ.CODCPJ " +
                        $"WHERE (DATA BETWEEN '{datainicial}' AND '{datafinal}') " +
                        "order by CRENDIMENTOS.CODRENDIMENTO";

                    var result = connection.Query<RendimentosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RendimentosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
