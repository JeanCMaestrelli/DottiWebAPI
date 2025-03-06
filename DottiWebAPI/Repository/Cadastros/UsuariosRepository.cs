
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
    public class UsuariosRepository : UsuariosInterface
    {
        private readonly DapperContext _context;
        private readonly Microsoft.AspNetCore.Hosting.IWebHostEnvironment _environment;

        public UsuariosRepository(DapperContext context, Microsoft.AspNetCore.Hosting.IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public ResponseDto AtualizarUsuarios(UsuarioDTO Usuarios)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CUsuarios set CODPERFIL = @CODPERFIL, NOME = @NOME, WHATS = @WHATS, EMAIL = @EMAIL, " +
                        "ATIVO = @ATIVO, ";

                    if(Usuarios.LOGIN != null && Usuarios.LOGIN != "")
                    {
                        query += $"LOGIN = '{Usuarios.LOGIN}',";
                    }
                    if (Usuarios.SENHA != null && Usuarios.SENHA != "")
                    {
                        query += $"SENHA = '{Usuarios.SENHA}',";
                    }
                     
                    query += " DTALTERACAO = @DTALTERACAO where CODUSUARIOS = @CODUSUARIOS";

                    if (_environment.IsDevelopment())
                    {
                        var dtc = Usuarios.DTCRIACAO.Split('/');
                        Usuarios.DTCRIACAO = $"{dtc[2]}/{dtc[1]}/{dtc[0]}";

                        var dta = Usuarios.DTALTERACAO.Split('/');
                        Usuarios.DTALTERACAO = $"{dta[2]}/{dta[1]}/{dta[0]}";
                    }

                    var usuario = new
                    {
                        CODUSUARIOS = Usuarios.CODUSUARIOS,
                        CODPERFIL = Usuarios.CODPERFIL,
                        NOME = Usuarios.NOME.ToUpper(),
                        WHATS = Usuarios.WHATS,
                        EMAIL = Usuarios.EMAIL,
                        ATIVO = Usuarios.ATIVO,
                        DTALTERACAO = Usuarios.DTALTERACAO,
                    };

                    var result = connection.Execute(query, usuario);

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

        public ResponseDto CadastrarUsuarios(UsuarioDTO Usuarios)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into CUsuarios " +
                        "(CODPERFIL,NOME,WHATS,EMAIL,LOGIN,SENHA,ATIVO,DTCRIACAO,DTALTERACAO) " +
                        "values " +
                        "(@CODPERFIL,@NOME,@WHATS,@EMAIL,@LOGIN,@SENHA,@ATIVO,@DTCRIACAO,@DTALTERACAO)";

                    if (_environment.IsDevelopment())
                    {
                        var dtc = Usuarios.DTCRIACAO.Split('/');
                        Usuarios.DTCRIACAO = $"{dtc[2]}/{dtc[1]}/{dtc[0]}";

                        var dta = Usuarios.DTALTERACAO.Split('/');
                        Usuarios.DTALTERACAO = $"{dta[2]}/{dta[1]}/{dta[0]}";
                    }

                    var usuario = new
                    {
                        CODPERFIL = Usuarios.CODPERFIL,
                        NOME = Usuarios.NOME.ToUpper(),
                        WHATS = Usuarios.WHATS,
                        EMAIL = Usuarios.EMAIL,
                        LOGIN = Usuarios.LOGIN,
                        SENHA = Usuarios.SENHA,
                        ATIVO = Usuarios.ATIVO,
                        DTCRIACAO = Usuarios.DTCRIACAO,
                        DTALTERACAO = Usuarios.DTALTERACAO,
                    };

                    var result = connection.Execute(query, usuario);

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

        public ResponseDto DeletarUsuarios(string codusuarios)
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    var query = $"delete CUsuarios where CODUSUARIOS = {codusuarios}";

                    var result = connection.Execute(query);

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

        public ResponseDtoWithData<UsuarioDTO> GetAllUsuarios()
        {
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    string query = $"select cusuarios.*,cperfilacesso.perfil from cusuarios,CPERFILACESSO " +
                        $"where CUSUARIOS.codperfil = CPERFILACESSO.codperfil " +
                        $"order by cusuarios.codusuarios";

                    var result = connection.Query<UsuarioDTO>(query);


                    if (result.Count() == 0)
                    {
                        return new ResponseDtoWithData<UsuarioDTO>
                        {
                            IsOk = false,
                            Error = "Verifique usuário e senha.",
                            Data = new List<UsuarioDTO>()
                        };
                    }

                    foreach (var item in result)
                    {
                        //item.LOGIN = "";
                        item.SENHA = "";
                    }

                    return new ResponseDtoWithData<UsuarioDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (SqlException e)
                {
                    return new ResponseDtoWithData<UsuarioDTO>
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
