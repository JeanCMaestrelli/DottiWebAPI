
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
    public class ImpostosRepository : ImpostoInterface
    {
        private readonly DapperContext _context;

        public ImpostosRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarImpostos(ImpostosDTO Impostos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CImpostos set DESCRICAO = @DESCRICAO," +
                        "ALIQUOTA = @ALIQUOTA," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODIMPOSTO = @CODIMPOSTO";

                    var tipo = new
                    {
                        CODIMPOSTO = Impostos.CODIMPOSTO,
                        DESCRICAO = Impostos.DESCRICAO.ToUpper(),
                        ALIQUOTA = Impostos.ALIQUOTA.Replace(",","."),
                        CODUSUARIOALT = Impostos.CODUSUARIOALT,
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

        public ResponseDto CadastrarImpostos(ImpostosDTO Impostos)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CImpostos " +
                        "(DESCRICAO,ALIQUOTA,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@DESCRICAO,@ALIQUOTA,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        DESCRICAO = Impostos.DESCRICAO.ToUpper(),
                        ALIQUOTA = Impostos.ALIQUOTA.Replace(",","."),
                        CODUSUARIOCAD = 1,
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

        public ResponseDto DeletarImpostos(int codimposto)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CImpostos where codimposto = {codimposto}";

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

        public ResponseDtoWithData<ImpostosDTO> GetAllImpostos()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CImpostos " +
                        "order by CImpostos.CODIMPOSTO";

                    var result = connection.Query<ImpostosDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<ImpostosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<ImpostosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
