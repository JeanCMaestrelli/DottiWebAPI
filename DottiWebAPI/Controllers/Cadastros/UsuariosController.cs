

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Service;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class UsuariosController : ControllerBase
    {
        private readonly UsuariosInterface _CadUsuarios;
        public UsuariosController(UsuariosInterface CadUsuariosInterface)
        {
            _CadUsuarios = CadUsuariosInterface;
        }

        [HttpGet]
        [Route("getallUsuarios")]
        [Authorize]
        public ActionResult<UsuarioDTO> GetAllUsuariosAsync()
        {

            var Usuarios = _CadUsuarios.GetAllUsuarios();

            if (Usuarios.IsOk)
            {
                return Ok(new { Usuarios = Usuarios.Data });
            }
            else
            {
                return BadRequest(new { message = Usuarios.Error });
            }
        }

        [HttpPost]
        [Route("cadUsuarios")]
        [Authorize]
        public ActionResult<UsuarioDTO> CadastrarUsuariosAsync([FromBody] UsuarioDTO Usuarios)
        {
            if (Usuarios == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadUsuarios.CadastrarUsuarios(Usuarios);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else 
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpPost]
        [Route("updateUsuarios")]
        [Authorize]
        public ActionResult<UsuarioDTO> UpdateUsuariosAsync([FromBody] UsuarioDTO Usuarios)
        {
            if (Usuarios == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadUsuarios.AtualizarUsuarios(Usuarios);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpDelete]
        [Route("deleteUsuarios")]
        [Authorize]
        public ActionResult<UsuarioDTO> DeleteUsuariosAsync(string codusuarios)
        {
            if (codusuarios == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadUsuarios.DeletarUsuarios(codusuarios);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }
    }
}
