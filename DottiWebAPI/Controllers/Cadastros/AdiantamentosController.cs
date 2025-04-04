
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
    public class AdiantamentosController : ControllerBase
    {
        private readonly AdiantamentosInterface _CadAdiantamentos;
        public AdiantamentosController(AdiantamentosInterface CadAdiantamentosInterface)
        {
            _CadAdiantamentos = CadAdiantamentosInterface;
        }

        [HttpGet]
        [Route("getallAdiantamentos")]
        [Authorize]
        public ActionResult<AdiantamentosDTO> GetAllAdiantamentosAsync()
        {

            var Adiantamentos = _CadAdiantamentos.GetAllAdiantamentos();

            if (Adiantamentos.IsOk)
            {
                return Ok(new { tipos = Adiantamentos.Data });
            }
            else
            {
                return BadRequest(new { message = Adiantamentos.Error });
            }
        }

        [HttpPost]
        [Route("cadAdiantamentos")]
        [Authorize]
        public ActionResult<AdiantamentosDTO> CadastrarAdiantamentosAsync([FromBody] AdiantamentosDTO Adiantamentos)
        {
            if (Adiantamentos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadAdiantamentos.CadastrarAdiantamentos(Adiantamentos);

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
        [Route("updateAdiantamentos")]
        [Authorize]
        public ActionResult UpdateAdiantamentosAsync([FromBody] AdiantamentosDTO Adiantamentos)
        {
            if (Adiantamentos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadAdiantamentos.AtualizarAdiantamentos(Adiantamentos);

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
        [Route("deleteAdiantamentos")]
        [Authorize]
        public ActionResult DeleteAdiantamentosAsync(int codadiantamento)
        {
            if (codadiantamento == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadAdiantamentos.DeletarAdiantamentos(codadiantamento);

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
