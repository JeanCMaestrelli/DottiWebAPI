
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
    public class RendimentosController : ControllerBase
    {
        private readonly RendimentosInterface _CadRendimentos;
        public RendimentosController(RendimentosInterface CadRendimentosInterface)
        {
            _CadRendimentos = CadRendimentosInterface;
        }

        [HttpGet]
        [Route("getallRendimentos")]
        [Authorize]
        public ActionResult<RendimentosDTO> GetAllRendimentosAsync()
        {

            var Rendimentos = _CadRendimentos.GetAllRendimentos();

            if (Rendimentos.IsOk)
            {
                return Ok(new { tipos = Rendimentos.Data });
            }
            else
            {
                return BadRequest(new { message = Rendimentos.Error });
            }
        }

        [HttpPost]
        [Route("cadRendimentos")]
        [Authorize]
        public ActionResult<RendimentosDTO> CadastrarRendimentosAsync([FromBody] RendimentosDTO Rendimentos)
        {
            if (Rendimentos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadRendimentos.CadastrarRendimentos(Rendimentos);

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
        [Route("updateRendimentos")]
        [Authorize]
        public ActionResult UpdateRendimentosAsync([FromBody] RendimentosDTO Rendimentos)
        {
            if (Rendimentos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadRendimentos.AtualizarRendimentos(Rendimentos);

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
        [Route("deleteRendimentos")]
        [Authorize]
        public ActionResult DeleteRendimentosAsync(int codrendimento)
        {
            if (codrendimento == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadRendimentos.DeletarRendimentos(codrendimento);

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
