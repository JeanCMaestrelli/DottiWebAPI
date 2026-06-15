using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;
using System.Runtime.Intrinsics.X86;

namespace DottiWebAPI.Repository.Cadastros
{
    public class OutrasReceitasRepository : OutrasReceitasInterface
    {
        private readonly DapperContext _context;
        public OutrasReceitasRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDto AtualizarOutrasReceitas(OutrasReceitasDTO OutrasReceitas)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update COTRECEITAS set " +
                        "CODNUCLEO = @CODNUCLEO," +
                        "VALOR = @VALOR," +
                        "PORCENT = @PORCENT," +
                        "DATA = @DATA," +
                        "CODGERENCIAL = @CODGERENCIAL," +
                        "DESCRICAO = @DESCRICAO," +
                        "CODUSUARIOALT = @CODUSUARIOALT," +
                        "DTALTERACAO = @DTALTERACAO, " +
                        "ATIVO = @ATIVO " +
                        "where  CODOTRECEITAS = @CODOTRECEITAS";

                    var tipo = new
                    {
                        CODOTRECEITAS = OutrasReceitas.CODOTRECEITAS,
                        CODNUCLEO = OutrasReceitas.CODNUCLEO,
                        VALOR = OutrasReceitas.VALOR.Replace(".","").Replace(",","."),
                        PORCENT = OutrasReceitas.PORCENT.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(OutrasReceitas.DATA),
                        CODGERENCIAL = OutrasReceitas.CODGERENCIAL,
                        DESCRICAO = OutrasReceitas.DESCRICAO,
                        CODUSUARIOALT = OutrasReceitas.CODUSUARIOALT,
                        DTALTERACAO = DateTime.Now,
                        ATIVO = OutrasReceitas.ATIVO,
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

        public ResponseDto CadastrarOutrasReceitas(OutrasReceitasDTO OutrasReceitas)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into COTRECEITAS " +
                        "(CODNUCLEO,VALOR,PORCENT,DATA,CODGERENCIAL,DESCRICAO,CODUSUARIOCAD,DTCRIACAO,ATIVO) " +
                        "values " +
                        "(@CODNUCLEO,@VALOR,@PORCENT,@DATA,@CODGERENCIAL,@DESCRICAO,@CODUSUARIOCAD,@DTCRIACAO,@ATIVO)";

                    var tipo = new
                    {
                        CODNUCLEO = OutrasReceitas.CODNUCLEO,
                        VALOR = OutrasReceitas.VALOR.Replace(".", "").Replace(",", "."),
                        PORCENT = OutrasReceitas.PORCENT.Replace(".", "").Replace(",", "."),
                        DATA = Convert.ToDateTime(OutrasReceitas.DATA),
                        CODGERENCIAL = OutrasReceitas.CODGERENCIAL,
                        DESCRICAO = OutrasReceitas.DESCRICAO,
                        CODUSUARIOCAD = OutrasReceitas.CODUSUARIOCAD,
                        DTCRIACAO = DateTime.Now,
                        ATIVO = OutrasReceitas.ATIVO,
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

        public ResponseDto DeletarOutrasReceitas(int codot)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete COTRECEITAS where CODOTRECEITAS = {codot}";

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

        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitas()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select COTRECEITAS.CODOTRECEITAS," +
                        $"COTRECEITAS.CODNUCLEO," +
                        $"FORMAT(COTRECEITAS.VALOR, 'N', 'pt-BR') AS VALOR," +
                        $"FORMAT(COTRECEITAS.PORCENT, 'N', 'pt-BR') AS PORCENT," +
                        $"FORMAT(COTRECEITAS.DATA, 'dd/MM/yyyy') as DATA," +
                        $"COTRECEITAS.CODGERENCIAL," +
                        $"COTRECEITAS.DESCRICAO," +
                        $"COTRECEITAS.CODUSUARIOCAD," +
                        $"COTRECEITAS.DTCRIACAO," +
                        $"COTRECEITAS.CODUSUARIOALT," +
                        $"COTRECEITAS.DTALTERACAO," +
                        $"COTRECEITAS.ATIVO," +
                        $"CNUCLEOS.NUCLEO," +
                        $"CGERENCIAL.DESCRICAO as DESCGER, " +
                        $"CGERENCIAL.CGERENCIAL as CGERENCIAL " +
                        $"from COTRECEITAS " +
                        $"inner join CNUCLEOS ON " +
                        $"COTRECEITAS.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"inner join CGERENCIAL ON " +
                        $"COTRECEITAS.CODGERENCIAL = CGERENCIAL.CODGERENCIAL";

                    var result = connection.Query<OutrasReceitasDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitas(string dtinicial,string dtfinal)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select COTRECEITAS.CODOTRECEITAS," +
                        $"COTRECEITAS.CODNUCLEO," +
                        $"FORMAT(COTRECEITAS.VALOR, 'N', 'pt-BR') AS VALOR," +
                        $"FORMAT(COTRECEITAS.PORCENT, 'N', 'pt-BR') AS PORCENT," +
                        $"FORMAT(COTRECEITAS.DATA, 'dd/MM/yyyy') as DATA," +
                        $"COTRECEITAS.CODGERENCIAL," +
                        $"COTRECEITAS.DESCRICAO," +
                        $"COTRECEITAS.CODUSUARIOCAD," +
                        $"COTRECEITAS.DTCRIACAO," +
                        $"COTRECEITAS.CODUSUARIOALT," +
                        $"COTRECEITAS.DTALTERACAO," +
                        $"COTRECEITAS.ATIVO," +
                        $"CNUCLEOS.NUCLEO," +
                        $"CGERENCIAL.DESCRICAO as DESCGER, " +
                        $"CGERENCIAL.CGERENCIAL as CGERENCIAL " +
                        $"from COTRECEITAS " +
                        $"inner join CNUCLEOS ON " +
                        $"COTRECEITAS.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"inner join CGERENCIAL ON " +
                        $"COTRECEITAS.CODGERENCIAL = CGERENCIAL.CODGERENCIAL " +
                        $"where COTRECEITAS.DATA >= '{dtinicial}' and COTRECEITAS.DATA < '{Convert.ToDateTime(dtfinal).AddDays(1).ToString("dd/MM/yyyy")}' " +
                        $"and COTRECEITAS.ATIVO = 1";

                    var result = connection.Query<OutrasReceitasDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitasLegado(string dtinicial, string dtfinal)
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = $"select COTRECEITAS.CODOTRECEITAS," +
                        $"COTRECEITAS.CODNUCLEO," +
                        $"FORMAT(COTRECEITAS.VALOR, 'N', 'pt-BR') AS VALOR," +
                        $"FORMAT(COTRECEITAS.PORCENT, 'N', 'pt-BR') AS PORCENT," +
                        $"FORMAT(COTRECEITAS.DATA, 'dd/MM/yyyy') as DATA," +
                        $"COTRECEITAS.CODGERENCIAL," +
                        $"COTRECEITAS.DESCRICAO," +
                        $"COTRECEITAS.CODUSUARIOCAD," +
                        $"COTRECEITAS.DTCRIACAO," +
                        $"COTRECEITAS.CODUSUARIOALT," +
                        $"COTRECEITAS.DTALTERACAO," +
                        $"COTRECEITAS.ATIVO," +
                        $"CNUCLEOS.NUCLEO," +
                        $"CGERENCIAL.DESCRICAO as DESCGER, " +
                        $"CGERENCIAL.CGERENCIAL as CGERENCIAL " +
                        $"from COTRECEITAS " +
                        $"inner join CNUCLEOS ON " +
                        $"COTRECEITAS.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"inner join CGERENCIAL ON " +
                        $"COTRECEITAS.CODGERENCIAL = CGERENCIAL.CODGERENCIAL " +
                        $"where COTRECEITAS.DATA >= '{dtinicial}' and COTRECEITAS.DATA < '{Convert.ToDateTime(dtfinal).AddDays(1).ToString("dd/MM/yyyy")}' " +
                        $"and COTRECEITAS.ATIVO = 1";

                    var result = connection.Query<OutrasReceitasDTO>(query);

                    connection.Close();
                    connection.Dispose();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<OutrasReceitasDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }
    }
}
