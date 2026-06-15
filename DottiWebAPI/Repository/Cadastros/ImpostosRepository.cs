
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
                    var query = "update CImpostos set " +
                        "DESCRICAO = @DESCRICAO," +
                        "ALIQUOTA = @ALIQUOTA," +
                        "CGERENCIAL = @CGERENCIAL," +
                        "RECEITAS = @RECEITAS," +
                        "REPASSE = @REPASSE," +
                        "FUNDO = @FUNDO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO =  @DTALTERACAO " +
                        "where  CODIMPOSTO = @CODIMPOSTO";

                    var tipo = new
                    {
                        CODIMPOSTO = Impostos.CODIMPOSTO,
                        DESCRICAO = Impostos.DESCRICAO.ToUpper(),
                        ALIQUOTA = Impostos.ALIQUOTA.Replace(",","."),
                        CGERENCIAL = Impostos.CGERENCIAL,
                        RECEITAS = Impostos.RECEITAS,
                        REPASSE = Impostos.REPASSE,
                        FUNDO = Impostos.FUNDO,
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
                        "(DESCRICAO,ALIQUOTA,CGERENCIAL,RECEITAS,REPASSE,FUNDO,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@DESCRICAO,@ALIQUOTA,@CGERENCIAL,@RECEITAS,@REPASSE,@FUNDO,@CODUSUARIOCAD,@DTCRIACAO)";

                    var tipo = new
                    {
                        DESCRICAO = Impostos.DESCRICAO.ToUpper(),
                        ALIQUOTA = Impostos.ALIQUOTA.Replace(",","."),
                        CGERENCIAL = Impostos.CGERENCIAL,
                        RECEITAS = Impostos.RECEITAS,
                        REPASSE = Impostos.REPASSE,
                        FUNDO = Impostos.FUNDO,
                        CODUSUARIOCAD = Impostos.CODUSUARIOCAD,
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
                    string query = $@"SELECT CIMPOSTOS.CODIMPOSTO,
                    CIMPOSTOS.DESCRICAO,
                    CIMPOSTOS.ALIQUOTA,
                    CIMPOSTOS.CGERENCIAL,
                    CIMPOSTOS.RECEITAS,
                    CIMPOSTOS.REPASSE,
                    CIMPOSTOS.FUNDO,
                    CGERENCIAL.DESCRICAO AS DESCGER,
                    CIMPOSTOS.CODUSUARIOCAD,
                    CIMPOSTOS.DTCRIACAO,
                    CIMPOSTOS.CODUSUARIOALT,
                    CIMPOSTOS.DTALTERACAO
                     FROM CIMPOSTOS
                    LEFT JOIN CGERENCIAL ON
                    CIMPOSTOS.CGERENCIAL = CGERENCIAL.CGERENCIAL 
                    ORDER BY CIMPOSTOS.CGERENCIAL; ";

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
