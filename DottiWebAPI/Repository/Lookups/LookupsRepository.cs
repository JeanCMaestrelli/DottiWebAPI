using Dapper;

using DottiWebAPI.Context;
using DottiWebAPI.Interfaces.Lookups;
using DottiWebAPI.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DottiWebAPI.Repository.Lookups
{
    public class LookupsRepository : LookupsInterface
    {
        private readonly DapperContext _context;

        public LookupsRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<PerfilAcessoDTO> GetAllPerfilAcesso()
        {
            var query = "SELECT * FROM CPERFILACESSO";
           
            using (var connection = _context.CreateConnection())
            {
                try
                {

                    var result = connection.Query<PerfilAcessoDTO>(query);

                    return new ResponseDtoWithData<PerfilAcessoDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
                catch (Exception ex)
                {
                    return new ResponseDtoWithData<PerfilAcessoDTO>
                    {
                        IsOk = false,
                        Error = ex.Message
                    };
                }
                finally
                {
                    connection.Close();
                    connection.Dispose();
                }
            }
        }

        public ResponseDto GetPermissoesTelas(string codperfil, string tela, string tipoacesso)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    bool permitido = false;
                    //string query = $"select * from CPARAMTELAS where codperfil = '{codperfil}' and tela = '{tela.ToUpper()}'";

                    string query = "select CTELAS.CODTELA," +
                        "CPERFILXTELAS.CODPERFIL," +
                        "CTELAS.TELA," +
                        "CTELAS.DESCRICAO," +
                        "CPERFILXTELAS.LER," +
                        "CPERFILXTELAS.SALVAR," +
                        "CPERFILXTELAS.EDITAR," +
                        "CPERFILXTELAS.EXCLUIR," +
                        "CPERFILXTELAS.CODUSUARIOCAD," +
                        "CPERFILXTELAS.CODUSUARIOALT," +
                        "CPERFILXTELAS.DTCRIACAO," +
                        "CPERFILXTELAS.DTALTERACAO " +
                        "from " +
                        "CTELAS,CPERFILXTELAS " +
                        "where " +
                        "CTELAS.CODTELA = CPERFILXTELAS.CODTELA and " +
                        $"CPERFILXTELAS.CODPERFIL = '{codperfil}' and CTELAS.TELA = '{tela.ToUpper()}' " +
                        $"order by CTELAS.TELA";

                    var result = connection.Query<TelasDTO>(query);

                    if (result.Count() == 0)
                    {
                        return new ResponseDto
                        {
                            IsOk = false,
                            Error = "Verifique suas permissões de acesso com o administrador do sistema.",
                        };
                    }

                    if(tipoacesso == "LER" && result.ToList()[0].LER == "True")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "SALVAR" && result.ToList()[0].SALVAR == "True")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "EDITAR" && result.ToList()[0].EDITAR == "True")
                    {
                        permitido = true;
                    }
                    else if (tipoacesso == "EXCLUIR" && result.ToList()[0].EXCLUIR == "True")
                    {
                        permitido = true;
                    }

                    return new ResponseDto
                    {
                        IsOk = permitido,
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

        public ResponseDtoWithData<TelasDTO> GetAllPermissoes(string codperfil)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = "select CTELAS.CODTELA, " +
                        "CPERFILXTELAS.CODPERFIL, " +
                        "CPERFILACESSO.PERFIL, " +
                        "CTELAS.TELA, " +
                        "CTELAS.DESCRICAO, " +
                        "CPERFILXTELAS.LER, " +
                        "CPERFILXTELAS.SALVAR, " +
                        "CPERFILXTELAS.EDITAR, " +
                        "CPERFILXTELAS.EXCLUIR, " +
                        "CPERFILXTELAS.CODUSUARIOCAD, " +
                        "CPERFILXTELAS.CODUSUARIOALT, " +
                        "CPERFILXTELAS.DTCRIACAO, " +
                        "CPERFILXTELAS.DTALTERACAO " +
                        "from " +
                        "CTELAS,CPERFILXTELAS,CPERFILACESSO " +
                        "where " +
                        "CTELAS.CODTELA = CPERFILXTELAS.CODTELA and " +
                        "CPERFILXTELAS.CODPERFIL = CPERFILACESSO.CODPERFIL and " +
                        $"CPERFILXTELAS.CODPERFIL = '{codperfil}' " +
                        "order by CTELAS.TELA";

                    var result = connection.Query<TelasDTO>(query);

                    if (result.Count() == 0)
                    {
                        return new ResponseDtoWithData<TelasDTO>
                        {
                            IsOk = false,
                            Error = "Permissões não encontradas !!!",
                            Data =  new List<TelasDTO>()
                        };
                    }

                    return new ResponseDtoWithData<TelasDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };

                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<TelasDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message}",
                        Data = new List<TelasDTO>()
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
