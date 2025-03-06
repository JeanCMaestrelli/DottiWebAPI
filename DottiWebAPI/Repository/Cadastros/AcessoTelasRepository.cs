using Dapper;
using Microsoft.AspNetCore.Components.Forms;
using System.Runtime.ConstrainedExecution;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Repository.Cadastros
{
    public class AcessoTelasRepository : AcessoTelasInterface
    {
        private readonly DapperContext _context;
        public AcessoTelasRepository(DapperContext context)
        {
            _context = context;
        }
        public ResponseDto UpdatePermissoesTelas(List<TelasDTO> telas)
        {
            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "update CPERFILXTELAS set LER = @LER ,SALVAR = @SALVAR ,EDITAR = @EDITAR ,EXCLUIR = @EXCLUIR, CODUSUARIOALT = @CODUSUARIOALT, DTALTERACAO = @DTALTERACAO " +
                                            "where  CODTELA = @CODTELA and CODPERFIL = @CODPERFIL";

                    foreach (TelasDTO tela in telas)
                    {
                        var tipo = new
                        {
                            LER = tela.LER,
                            SALVAR = tela.SALVAR,
                            EDITAR = tela.EDITAR,
                            EXCLUIR = tela.EXCLUIR,
                            CODUSUARIOALT = tela.CODUSUARIOALT,
                            DTALTERACAO = Convert.ToDateTime(tela.DTALTERACAO),
                            CODTELA = tela.CODTELA,
                            CODPERFIL = tela.CODPERFIL,
                        };

                        var result = connection.Execute(query, tipo);
                    }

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
    }
}
