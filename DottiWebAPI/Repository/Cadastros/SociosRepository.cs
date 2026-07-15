
using System.Data;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Context;
using Dapper;
using System.Collections.Generic;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text.RegularExpressions;


namespace DottiWebAPI.Repository.Login
{
    public class SociosRepository : SociosInterface
    {
        private readonly DapperContext _context;
        private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _environment;

        public SociosRepository(DapperContext context, Microsoft.AspNetCore.Hosting.IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        public ResponseDto Participacoes(SociosDTO Socios)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    foreach (var part in Socios.PARTICIPACAO)
                    {
                        if (part.CODPART == 0)
                        {
                            var datainicio = part.DATAINICIO == "" ? null : part.DATAINICIO;
                            var datafim = part.DATAFIM == "" ? null : part.DATAFIM;
                            var data = new
                            {
                                CODSOCIO = Socios.CODSOCIO,
                                CODGRUPO = part.CODGRUPO,
                                STEP = part.STEP,
                                PORCENTAGEM = part.PORCENTAGEM.Replace(",", "."),
                                CODNUCLEO = part.CODNUCLEO,
                                DATAINICIO = datainicio,
                                DATAFIM = datafim,
                                CODUSUARIOCAD = Socios.CODUSUARIOALT,
                                DTCRIACAO = DateTime.Now,
                            };
                            var qryinsert = "insert into CSOCIOSPARTICIPACAO " +
                                "(CODSOCIO,CODGRUPO,STEP,PORCENTAGEM,CODNUCLEO,DATAINICIO,DATAFIM," +
                                "CODUSUARIOCAD,DTCRIACAO) " +
                                "values " +
                                "(@CODSOCIO,@CODGRUPO,@STEP,@PORCENTAGEM,@CODNUCLEO,@DATAINICIO,@DATAFIM," +
                                "@CODUSUARIOCAD,@DTCRIACAO); " +
                                "SELECT SCOPE_IDENTITY() AS CODPART;";

                            int newCodPart = connection.QuerySingle<int>(qryinsert, data);


                            qryinsert = "insert into HSOCIOSPARTICIPACAO " +
                                "(TIPO, CODPART,CODSOCIO,CODGRUPO,STEP,PORCENTAGEM,CODNUCLEO,DATAINICIO,DATAFIM," +
                                "CODUSUARIOCAD,DTCRIACAO) " +
                                "values " +
                                $"('I','{newCodPart}',@CODSOCIO,@CODGRUPO,@STEP,@PORCENTAGEM,@CODNUCLEO,@DATAINICIO,@DATAFIM," +
                                "@CODUSUARIOCAD,@DTCRIACAO)";
                            connection.Execute(qryinsert, data);
                        }
                        else if (part.DELETED)
                        {
                            var data = new
                            {
                                CODPART = part.CODPART,
                                CODSOCIO = part.CODSOCIO,
                            };
                            var qrydel = "delete from CSOCIOSPARTICIPACAO " +
                                "where " +
                                "CODPART = @CODPART and CODSOCIO = @CODSOCIO";
                            connection.Execute(qrydel, data);

                            var data2 = new
                            {
                                CODUSUARIOALT = Socios.CODUSUARIOALT,
                                DTALTERACAO = DateTime.Now,
                                CODPART = part.CODPART,
                                CODSOCIO = part.CODSOCIO,
                            };
                            qrydel = "update HSOCIOSPARTICIPACAO set TIPO = 'E', CODUSUARIOALT = @CODUSUARIOALT," +
                                "DTALTERACAO = @DTALTERACAO " +
                                "where " +
                                "CODPART = @CODPART and CODSOCIO = @CODSOCIO";
                            connection.Execute(qrydel, data2);

                        }
                        else
                        {
                            var datainicio = part.DATAINICIO == "" ? null : part.DATAINICIO;
                            var datafim = part.DATAFIM == "" ? null : part.DATAFIM;
                            var data = new 
                            {
                                CODPART = part.CODPART,
                                CODSOCIO = part.CODSOCIO,
                                CODGRUPO = part.CODGRUPO,
                                STEP = part.STEP,
                                PORCENTAGEM = part.PORCENTAGEM.Replace(",", "."),
                                CODNUCLEO = part.CODNUCLEO,
                                DATAINICIO = datainicio,
                                DATAFIM = datafim,
                                CODUSUARIOALT = Socios.CODUSUARIOALT,
                                DTALTERACAO = DateTime.Now
                            };
                            var qryupdate = "update CSOCIOSPARTICIPACAO set " +
                                "CODGRUPO = @CODGRUPO,STEP = @STEP,PORCENTAGEM = @PORCENTAGEM,CODNUCLEO = @CODNUCLEO," +
                                "DATAINICIO = @DATAINICIO,DATAFIM = @DATAFIM," +
                                "CODUSUARIOALT = @CODUSUARIOALT,DTALTERACAO = @DTALTERACAO " +
                                "where " +
                                "CODPART = @CODPART and CODSOCIO = @CODSOCIO";

                            int update = connection.Execute(qryupdate, data);

                            var data3 = new
                            {
                                CODPART = part.CODPART,
                                CODSOCIO = part.CODSOCIO,
                                CODGRUPO = part.CODGRUPO,
                                STEP = part.STEP,
                                PORCENTAGEM = part.PORCENTAGEM.Replace(",", "."),
                                CODNUCLEO = part.CODNUCLEO,
                                DATAINICIO = datainicio,
                                DATAFIM = datafim,
                                CODUSUARIOCAD = Socios.CODUSUARIOALT,
                                DTCRIACAO = DateTime.Now,
                                CODUSUARIOALT = Socios.CODUSUARIOALT,
                                DTALTERACAO = DateTime.Now,
                            };

                            qryupdate = "insert into HSOCIOSPARTICIPACAO " +
                                "(TIPO, CODPART,CODSOCIO,CODGRUPO,STEP,PORCENTAGEM,CODNUCLEO,DATAINICIO,DATAFIM," +
                                "CODUSUARIOCAD,DTCRIACAO,CODUSUARIOALT,DTALTERACAO) " +
                                "values " +
                                $"('A',@CODPART,@CODSOCIO,@CODGRUPO,@STEP,@PORCENTAGEM,@CODNUCLEO,@DATAINICIO,@DATAFIM," +
                                "@CODUSUARIOCAD,@DTCRIACAO,@CODUSUARIOALT,@DTALTERACAO)";
                            connection.Execute(qryupdate, data3);
                        }
                    }

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = "",
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }

            }
        }

        public ResponseDto AtualizarSocios(SociosDTO Socios)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CSOCIOS set " +
                        "NOME = @NOME, EMAIL = @EMAIL, DATAINICIO = @DATAINICIO, " +
                        "ATIVO = @ATIVO, ADIANTAMENTO = @ADIANTAMENTO, WHATSAPP = @WHATS, " +
                        "DTALTERACAO = @DTALTERACAO, CODUSUARIOALT = @CODUSUARIOALT " +
                        "where CODSOCIO = @CODSOCIO";

                    var socio = new
                    {
                        CODSOCIO = Socios.CODSOCIO,
                        NOME = Socios.NOME.ToUpper().Trim(),
                        EMAIL = Socios.EMAIL.ToUpper().Trim(),
                        DATAINICIO = Convert.ToDateTime(Socios.DATAINICIO),
                        ATIVO = Socios.ATIVO,
                        DTALTERACAO = DateTime.Now,
                        CODUSUARIOALT = Socios.CODUSUARIOALT,
                        ADIANTAMENTO = Socios.ADIANTAMENTO,
                        WHATS = Socios.WHATSAPP,
                    };

                    var result = connection.Execute(query, socio);

                    var cad = new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };

                    if (Socios.PARTICIPACAO != null)
                    {
                        cad = Participacoes(Socios);
                    }

                    return cad;
                }
                catch (SqlException e)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDto CadastrarSocios(SociosDTO Socios)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CSocios " +
                        "(NOME,EMAIL,DATAINICIO,ATIVO,DTCRIACAO,CODUSUARIOCAD,ADIANTAMENTO,WHATSAPP) " +
                        "values " +
                        "(@NOME,@EMAIL,@DATAINICIO,@ATIVO,@DTCRIACAO,@CODUSUARIOCAD,@ADIANTAMENTO,@WHATSAPP); " +
                        "SELECT SCOPE_IDENTITY() AS CODSOCIO;";

                    var socio = new
                    {
                        NOME = Socios.NOME.ToUpper().Trim(),
                        EMAIL = Socios.EMAIL.ToUpper().Trim(),
                        DATAINICIO = Convert.ToDateTime(Socios.DATAINICIO),
                        ATIVO = Socios.ATIVO,
                        DTCRIACAO = DateTime.Now,
                        CODUSUARIOCAD = Socios.CODUSUARIOCAD,
                        ADIANTAMENTO = Socios.ADIANTAMENTO,
                        WHATSAPP = Socios.WHATSAPP
                    };

                    int newCodSocio = connection.QuerySingle<int>(query, socio);

                    var cad = new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };

                    if (Socios.PARTICIPACAO != null)
                    {
                        Socios.CODSOCIO = newCodSocio;
                        cad = Participacoes(Socios);
                    }

                    return cad;

                }
                catch (SqlException e)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDto DeletarSocios(string codSocio)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CSocios where CODSOCIO = {codSocio}";

                    var result = connection.Execute(query);

                    var qrydel = $"delete from CSOCIOSPARTICIPACAO where CODSOCIO = {codSocio}";
                    result = connection.Execute(qrydel);

                    qrydel = $"delete from  HSOCIOSPARTICIPACAO where CODSOCIO = {codSocio}";
                    result = connection.Execute(qrydel);

                    return new ResponseDto
                    {
                        IsOk = true,
                        Error = ""
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                    };
                }
                finally 
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<ParticipacaoDTO> getallParticipacoes(int CODSOCIO)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select CSP.CODPART," +
                        "CSP.CODSOCIO," +
                        "CSP.CODGRUPO," +
                        "CGRUPOS.GRUPO," +
                        "CSP.STEP," +
                        "FORMAT(CSP.PORCENTAGEM, 'N7', 'pt-BR') AS PORCENTAGEM," +
                        "CSP.CODNUCLEO," +
                        "CNUCLEOS.NUCLEO," +
                        "FORMAT(CSP.DATAINICIO, 'dd/MM/yyyy') as DATAINICIO," +
                        "FORMAT(CSP.DATAFIM, 'dd/MM/yyyy') as DATAFIM " +
                        "from CSOCIOSPARTICIPACAO as CSP " +
                        "INNER JOIN CGRUPOS ON CSP.CODGRUPO = CGRUPOS.CODGRUPO " +
                        "INNER JOIN CNUCLEOS ON CSP.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"where CSP.CODSOCIO = '{CODSOCIO}' order by CSP.CODPART";

                    var result = connection.Query<ParticipacaoDTO>(query);

                    return new ResponseDtoWithData<ParticipacaoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<ParticipacaoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<ParticipacaoDTO> getallParticipacoes()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select CSP.CODPART," +
                        "CSP.CODSOCIO," +
                        "CSP.CODGRUPO," +
                        "CGRUPOS.GRUPO," +
                        "FORMAT(CSP.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTAGEM," +
                        "CSP.CODNUCLEO," +
                        "CNUCLEOS.NUCLEO," +
                        "FORMAT(CSP.DATAINICIO, 'dd/MM/yyyy') as DATAINICIO," +
                        "FORMAT(CSP.DATAFIM, 'dd/MM/yyyy') as DATAFIM " +
                        "from CSOCIOSPARTICIPACAO as CSP " +
                        "INNER JOIN CGRUPOS ON CSP.CODGRUPO = CGRUPOS.CODGRUPO " +
                        "INNER JOIN CNUCLEOS ON CSP.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"order by CSP.CODPART";

                    var result = connection.Query<ParticipacaoDTO>(query);

                    return new ResponseDtoWithData<ParticipacaoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<ParticipacaoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<HParticipacaoDTO> getallHParticipacoes(int CODSOCIO)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    //string query = $"select TIPO,CODPART,CODSOCIO,CODGRUPO,PORCENTAGEM,CODNUCLEO," +
                    //    $"FORMAT(datainicio, 'dd/MM/yyyy') as datainicio," +
                    //    $"FORMAT(datafim, 'dd/MM/yyyy') as datafim," +
                    //    $"CODUSUARIOCAD,FORMAT(DTCRIACAO, 'dd/MM/yyyy HH:MM:ss') as DTCRIACAO," +
                    //    $"CODUSUARIOALT,FORMAT(DTALTERACAO, 'dd/MM/yyyy') as DTALTERACAO " +
                    //    $"from HSOCIOSPARTICIPACAO " +
                    //    $"where CODSOCIO = '{CODSOCIO}' order by DTCRIACAO";

                    string query = "select CSP.CODPART," +
                        "CSP.TIPO, +" +
                        "CSP.CODSOCIO," +
                        "CSP.CODGRUPO," +
                        "CGRUPOS.GRUPO," +
                        "CSP.STEP," +
                        "FORMAT(CSP.PORCENTAGEM, 'N', 'pt-BR') AS PORCENTAGEM," +
                        "CSP.CODNUCLEO," +
                        "CNUCLEOS.NUCLEO," +
                        "FORMAT(CSP.DATAINICIO, 'dd/MM/yyyy') as DATAINICIO," +
                        "FORMAT(CSP.DATAFIM, 'dd/MM/yyyy') as DATAFIM," +
                        "FORMAT(CSP.DTCRIACAO, 'dd/MM/yyyy HH:MM:ss') as DTCRIACAO," +
                        "CSP.CODUSUARIOCAD," +
                        "CSP.CODUSUARIOALT," +
                        "FORMAT(CSP.DTALTERACAO, 'dd/MM/yyyy HH:MM:ss') as DTALTERACAO " +
                        "from HSOCIOSPARTICIPACAO as CSP " +
                        "INNER JOIN CGRUPOS ON CSP.CODGRUPO = CGRUPOS.CODGRUPO " +
                        "INNER JOIN CNUCLEOS ON CSP.CODNUCLEO = CNUCLEOS.CODNUCLEO " +
                        $"where CSP.CODSOCIO = '{CODSOCIO}' order by CSP.CODPART";

                    var result = connection.Query<HParticipacaoDTO>(query);

                    return new ResponseDtoWithData<HParticipacaoDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<HParticipacaoDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<SociosDTO> GetAllSocios()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select codsocio,nome,email,whatsapp," +
                        $"FORMAT(datainicio, 'dd/MM/yyyy') as datainicio,ativo,adiantamento " +
                        $"from CSOCIOS order by codsocio";

                    var result = connection.Query<SociosDTO>(query);

                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<SociosDTO> GetSocio(int CODSOCIO)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select codsocio,nome,email,whatsapp," +
                        $"FORMAT(datainicio, 'dd/MM/yyyy') as datainicio,ativo,adiantamento " +
                        $"from CSOCIOS where codsocio = {CODSOCIO} order by codsocio";

                    var result = connection.Query<SociosDTO>(query);

                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDtoWithData<SociosDTO> GetAllSociosLegado()
        {
            using (var connection = _context.CreateLegadoConnection())
            {
                try
                {
                    string query = $"select codsocio,nome,email," +
                        $"FORMAT(datainicio, 'dd/MM/yyyy') as datainicio,ativo,adiantamento " +
                        $"from CSOCIOS order by codsocio";

                    var result = connection.Query<SociosDTO>(query);

                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<SociosDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }


    }
}
