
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
    public class ProvisoesController : ControllerBase
    {
        private readonly ProvisoesInterface _CadProvisoes;
        public ProvisoesController(ProvisoesInterface CadProvisoesInterface)
        {
            _CadProvisoes = CadProvisoesInterface;
        }

        [HttpGet]
        [Route("getallProvisoes")]
        [Authorize]
        public ActionResult<ProvisoesDTO> GetAllProvisoesAsync()
        {
            var Provisoes = _CadProvisoes.GetAllProvisoes();

            if (Provisoes.IsOk)
            {
                return Ok(new { provisoes = Provisoes.Data });
            }
            else
            {
                return BadRequest(new { message = Provisoes.Error });
            }
        }

        [HttpPost]
        [Route("cadProvisoes")]
        [Authorize]
        public ActionResult<ProvisoesDTO> CadastrarProvisoesAsync([FromBody] ProvisoesDTO Provisoes)
        {
            if (Provisoes == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadProvisoes.CadastrarProvisoes(Provisoes);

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
        [Route("updateProvisoes")]
        [Authorize]
        public ActionResult UpdateProvisoesAsync([FromBody] ProvisoesDTO Provisoes)
        {
            if (Provisoes == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadProvisoes.AtualizarProvisoes(Provisoes);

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
        [Route("deleteProvisoes")]
        [Authorize]
        public ActionResult DeleteProvisoesAsync(int codprovisao)
        {
            if (codprovisao == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadProvisoes.DeletarProvisoes(codprovisao);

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
