using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;

namespace DottiWebAPI.Controllers.Cadastros
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class AcessoTelasController : ControllerBase
    {
        private readonly AcessoTelasInterface _AcessoTelas;
        public AcessoTelasController(AcessoTelasInterface AcessoTelas)
        {
            _AcessoTelas = AcessoTelas;
        }

        [HttpPost]
        [Route("updatepermissoestelas")]
        [Authorize]
        public ActionResult UpdatePermissoesTelas([FromBody] List<TelasDTO> Telas)
        {
            if (Telas == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber as permissões." });
            }

            var retorno = _AcessoTelas.UpdatePermissoesTelas(Telas);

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
