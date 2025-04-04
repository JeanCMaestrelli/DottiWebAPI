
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
    public class RetencoesController : ControllerBase
    {
        private readonly RetencoesInterface _CadRetencoes;
        public RetencoesController(RetencoesInterface CadRetencoesInterface)
        {
            _CadRetencoes = CadRetencoesInterface;
        }

        [HttpGet]
        [Route("getallRetencoes")]
        [Authorize]
        public ActionResult<RetencoesDTO> GetAllRetencoesAsync()
        {

            var Retencoes = _CadRetencoes.GetAllRetencoes();

            if (Retencoes.IsOk)
            {
                return Ok(new { retencoes = Retencoes.Data });
            }
            else
            {
                return BadRequest(new { message = Retencoes.Error });
            }
        }

        [HttpPost]
        [Route("cadRetencoes")]
        [Authorize]
        public ActionResult<RetencoesDTO> CadastrarRetencoesAsync([FromBody] RetencoesDTO Retencoes)
        {
            if (Retencoes == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadRetencoes.CadastrarRetencoes(Retencoes);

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
        [Route("updateRetencoes")]
        [Authorize]
        public ActionResult UpdateRetencoesAsync([FromBody] RetencoesDTO Retencoes)
        {
            if (Retencoes == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadRetencoes.AtualizarRetencoes(Retencoes);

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
        [Route("deleteRetencoes")]
        [Authorize]
        public ActionResult DeleteRetencoesAsync(int codretencao)
        {
            if (codretencao == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadRetencoes.DeletarRetencoes(codretencao);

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
