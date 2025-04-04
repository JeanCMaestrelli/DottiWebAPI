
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
    public class CGerencialController : ControllerBase
    {
        private readonly CGerencialInterface _CadCGerencial;
        public CGerencialController(CGerencialInterface CadCGerencialInterface)
        {
            _CadCGerencial = CadCGerencialInterface;
        }

        [HttpGet]
        [Route("getallCGerencial")]
        [Authorize]
        public ActionResult<CGerencialDTO> GetAllCGerencialAsync()
        {

            var CGerencial = _CadCGerencial.GetAllCGerencial();

            if (CGerencial.IsOk)
            {
                return Ok(new { Gerencial = CGerencial.Data });
            }
            else
            {
                return BadRequest(new { message = CGerencial.Error });
            }
        }

        [HttpPost]
        [Route("cadCGerencial")]
        [Authorize]
        public ActionResult<CGerencialDTO> CadastrarCGerencialAsync([FromBody] CGerencialDTO CGerencial)
        {
            if (CGerencial == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadCGerencial.CadastrarCGerencial(CGerencial);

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
        [Route("updateCGerencial")]
        [Authorize]
        public ActionResult UpdateCGerencialAsync([FromBody] CGerencialDTO CGerencial)
        {
            if (CGerencial == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadCGerencial.AtualizarCGerencial(CGerencial);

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
        [Route("deleteCGerencial")]
        [Authorize]
        public ActionResult DeleteCGerencialAsync(int codgerencial)
        {
            if (codgerencial == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadCGerencial.DeletarCGerencial(codgerencial);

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
