using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class FundosReservaRepository : FundosReservaInterface
    {
        private readonly DapperContext _context;
        public FundosReservaRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarFundosReserva(FundosReservaDTO Retencoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CFUNDOSRESERVA set " +
                        "PORCENT = @PORCENT," +
                        "DESCRICAO = @DESCRICAO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO = @DTALTERACAO, " +
                        "ATIVO = @ATIVO " +
                        "where  CODFUNDORES = @CODFUNDORES";

                    var tipo = new
                    {
                        CODFUNDORES = Retencoes.CODFUNDORES,
                        PORCENT = Retencoes.PORCENT.Replace(".","").Replace(",","."),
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

        public ResponseDto CadastrarFundosReserva(FundosReservaDTO Retencoes)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CFUNDOSRESERVA " +
                        "(PORCENT,DESCRICAO,CODUSUARIOCAD,DTCRIACAO,ATIVO) " +
                        "values " +
                        "(@PORCENT,@DESCRICAO,@CODUSUARIOCAD,@DTCRIACAO,@ATIVO)";

                    var tipo = new
                    {
                        CODFUNDORES = Convert.ToInt16(string.IsNullOrEmpty(Retencoes.CODFUNDORES) ? "0" : Retencoes.CODFUNDORES),
                        PORCENT = Retencoes.PORCENT.Replace(".", "").Replace(",", "."),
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

        public ResponseDto DeletarFundosReserva(int codretencao)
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

        public ResponseDtoWithData<FundosReservaDTO> GetAllFundosReserva()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select CODFUNDORES," +
                        $"FORMAT(PORCENT, 'N2', 'pt-BR') AS PORCENT," +
                        $"DESCRICAO,CODUSUARIOCAD,DTCRIACAO,CODUSUARIOALT,DTALTERACAO,ATIVO from CFUNDOSRESERVA";

                    var result = connection.Query<FundosReservaDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<FundosReservaDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<FundosReservaDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
