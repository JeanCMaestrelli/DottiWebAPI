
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
    public class ImpostoController : ControllerBase
    {
        private readonly ImpostoInterface _CadImposto;
        public ImpostoController(ImpostoInterface CadImpostoInterface)
        {
            _CadImposto = CadImpostoInterface;
        }

        [HttpGet]
        [Route("getallimpostos")]
        [Authorize]
        public ActionResult<ImpostosDTO> GetAllImpostosAsync()
        {

            var Impostos = _CadImposto.GetAllImpostos();

            if (Impostos.IsOk)
            {
                return Ok(new { tipos = Impostos.Data });
            }
            else
            {
                return BadRequest(new { message = Impostos.Error });
            }
        }

        [HttpPost]
        [Route("cadImpostos")]
        [Authorize]
        public ActionResult<ImpostosDTO> CadastrarImpostosAsync([FromBody] ImpostosDTO Impostos)
        {
            if (Impostos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadImposto.CadastrarImpostos(Impostos);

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
        [Route("updateImpostos")]
        [Authorize]
        public ActionResult UpdateImpostosAsync([FromBody] ImpostosDTO Impostos)
        {
            if (Impostos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadImposto.AtualizarImpostos(Impostos);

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
        [Route("deleteImpostos")]
        [Authorize]
        public ActionResult DeleteImpostosAsync(int codImpostos)
        {
            if (codImpostos == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadImposto.DeletarImpostos(codImpostos);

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
