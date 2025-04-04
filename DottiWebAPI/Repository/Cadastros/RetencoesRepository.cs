using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class RetencoesRepository : RetencoesInterface
    {
        private readonly DapperContext _context;
        public RetencoesRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarRetencoes(RetencoesDTO Retencoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CRetencoes set " +
                        "CODNUCLEO = @CODNUCLEO," +
                        "VALOR = @VALOR," +
                        "DATA = @DATA," +
                        "CODTIPO = @CODTIPO," +
                        "DESCRICAO = @DESCRICAO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO = @DTALTERACAO, " +
                        "ATIVO = @ATIVO " +
                        "where  CODRETENCAO = @CODRETENCAO";

                    var tipo = new
                    {
                        CODRETENCAO = Retencoes.CODRETENCAO,
                        CODNUCLEO = Retencoes.CODNUCLEO,
                        VALOR = Retencoes.VALOR.Replace(".","").Replace(",","."),
                        DATA = Convert.ToDateTime(Retencoes.DATA),
                        CODTIPO = Retencoes.CODTIPO,
                        DESCRICAO = Retencoes.DESCRICAO,
                        CODUSUARIOALT = Retencoes.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                        ATIVO = Retencoes.ATIVO,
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

        public ResponseDto CadastrarRetencoes(RetencoesDTO Retencoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CRetencoes " +
                        "(CODNUCLEO,VALOR,DATA,CODTIPO,DESCRICAO,CODUSUARIOCAD,DTCRIACAO,ATIVO) " +
                        "values " +
                        "(@CODNUCLEO,@VALOR,@DATA,@CODTIPO,@DESCRICAO,@CODUSUARIOCAD,@DTCRIACAO,@ATIVO)";

                    var tipo = new
                    {
                        CODNUCLEO = Retencoes.CODNUCLEO,
                        VALOR = Retencoes.VALOR.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(Retencoes.DATA),
                        CODTIPO = Retencoes.CODTIPO,
                        DESCRICAO = Retencoes.DESCRICAO,
                        CODUSUARIOCAD = Retencoes.CODUSUARIOCAD,
                        DTCRIACAO = DateTime.Now,
                        ATIVO = Retencoes.ATIVO,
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

        public ResponseDto DeletarRetencoes(int codretencao)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CRetencoes where CODRETENCAO = {codretencao}";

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

        public ResponseDtoWithData<RetencoesDTO> GetAllRetencoes()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CRETENCOES.CODRETENCAO," +
                        $"CRETENCOES.CODNUCLEO," +
                        $"FORMAT(CRETENCOES.VALOR, 'N', 'pt-BR') AS VALOR," +
                        $"FORMAT(CRETENCOES.DATA, 'dd/MM/yyyy') as DATA," +
                        $"CRETENCOES.CODTIPO," +
                        $"CRETENCOES.DESCRICAO," +
                        $"CRETENCOES.CODUSUARIOCAD," +
                        $"CRETENCOES.DTCRIACAO," +
                        $"CRETENCOES.CODUSUARIOALT," +
                        $"CRETENCOES.DTALTERACAO," +
                        $"CRETENCOES.ATIVO," +
                        $"CNUCLEOS.NUCLEO," +
                        $"CTIPOS.TIPO " +
                        $"from CRETENCOES " +
                        $"inner join CNUCLEOS ON " +
                        $"CRETENCOES.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"inner join CTIPOS ON " +
                        $"CRETENCOES.CODTIPO = CTIPOS.CODTIPO";

                    var result = connection.Query<RetencoesDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<RetencoesDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<RetencoesDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
