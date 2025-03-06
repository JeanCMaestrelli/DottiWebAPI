
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Context;
using Dapper;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;


namespace DottiWebAPI.Repository.Login
{
    public class LoginRepositoty : LoginInterface
    {
        private DapperContext _context;
        public LoginRepositoty(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<UsuarioDTO> Logar(string USUARIO, string SENHA)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select * from CUSUARIOS where login = '{USUARIO}' and senha = '{SENHA}' and ativo = '1'";
                    var result = connection.Query<UsuarioDTO>(query);


                    if (result.Count() == 0)
                    {
                        connection.Close();
                        connection.Dispose();
                        return new ResponseDtoWithData<UsuarioDTO>
                        {
                            IsOk = false,
                            Error = "Verifique usuário e senha.",
                            Data = new List<UsuarioDTO>()
                        };
                    }

                    result.ElementAt(0).LOGIN = "";
                    result.ElementAt(0).SENHA = "";

                    query = $"select * from CPERFILACESSO where CODPERFIL = '{result.ElementAt(0).CODPERFIL}'";

                    var perfil = connection.Query<PerfilAcessoDTO>(query);
                    connection.Close();
                    connection.Dispose();

                    if (perfil.Count() == 0)
                    {
                        connection.Close();
                        connection.Dispose();
                        return new ResponseDtoWithData<UsuarioDTO>
                        {
                            IsOk = false,
                            Error = "Perfil de acesso não encontrado.",
                            Data = new List<UsuarioDTO>()
                        };
                    }

                    result.ElementAt(0).PERFILACESSO = perfil.ElementAt(0);

                    return new ResponseDtoWithData<UsuarioDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    connection.Close();
                    return new ResponseDtoWithData<UsuarioDTO>
                    {
                        IsOk = false,
                        Error = $"{e.Message} \n\n StackTrace: {e.StackTrace}",
                    };
                }
            }
        }

    }
}
