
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
    public class NucleosController : ControllerBase
    {
        private readonly NucleosInterface _CadNucleos;
        public NucleosController(NucleosInterface CadNucleosInterface)
        {
            _CadNucleos = CadNucleosInterface;
        }

        [HttpGet]
        [Route("getallNucleos")]
        [Authorize]
        public ActionResult<NucleosDTO> GetAllNucleosAsync()
        {

            var Nucleos = _CadNucleos.GetAllNucleos();

            if (Nucleos.IsOk)
            {
                return Ok(new { nucleos = Nucleos.Data });
            }
            else
            {
                return BadRequest(new { message = Nucleos.Error });
            }
        }

        [HttpPost]
        [Route("cadNucleos")]
        [Authorize]
        public ActionResult<NucleosDTO> CadastrarNucleosAsync([FromBody] NucleosDTO Nucleos)
        {
            if (Nucleos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadNucleos.CadastrarNucleos(Nucleos);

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
        [Route("updateNucleos")]
        [Authorize]
        public ActionResult UpdateNucleosAsync([FromBody] NucleosDTO Nucleos)
        {
            if (Nucleos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadNucleos.AtualizarNucleos(Nucleos);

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
        [Route("deleteNucleos")]
        [Authorize]
        public ActionResult DeleteNucleosAsync(int codnucleo)
        {
            if (codnucleo == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadNucleos.DeletarNucleos(codnucleo);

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
