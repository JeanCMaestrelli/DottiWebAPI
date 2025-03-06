using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.ConstrainedExecution;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Lookups;

namespace DottiWebAPI.Controllers.Lookups
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class LookupsController : ControllerBase
    {
        private readonly LookupsInterface _Lookups;
        public LookupsController(LookupsInterface Lookups)
        {
            _Lookups = Lookups;
        }

        [HttpGet]
        [Route("GetPermissoesTelas")]
        [Authorize]
        public ActionResult GetPermissoesTelas(string codperfil, string tela, string tipoacesso)
        {
            if (codperfil == null || tela == null || tipoacesso == null )
            {
                return BadRequest(new { message = "Não foi possivel Permissões de Telas. Erro post codperfil = null" });
            }

            var _permissoes = _Lookups.GetPermissoesTelas(codperfil,tela,tipoacesso);

            return Ok(new { permissao = _permissoes.IsOk });

        }

        [HttpGet]
        [Route("getallpermissoes")]
        [Authorize]
        public ActionResult GetAllPermissoes(string codperfil)
        {
            if (codperfil == null)
            {
                return BadRequest(new { message = "Não foi possivel Permissões de Telas. Erro post codperfil = null" });
            }

            var _permissoes = _Lookups.GetAllPermissoes(codperfil);

            if (_permissoes.IsOk)
            {
                return Ok(new { permissoes = _permissoes.Data });
            }
            else
            {
                return BadRequest(new { message = _permissoes.Error });
            }
        }

        [HttpGet]
        [Route("getallperfilacesso")]
        [Authorize]
        public ActionResult GetAllPerfilAcesso()
        {
            var _perfil = _Lookups.GetAllPerfilAcesso();

            if (_perfil.IsOk)
            {
                return Ok(new { perfil = _perfil.Data });
            }
            else
            {
                return BadRequest(new { message = _perfil.Error });
            }
        }
       

        [HttpGet]
        [Route("verificarToken")]
        [Authorize]
        public ActionResult verificarToken()
        {
            return Ok();
        }

    }
}
