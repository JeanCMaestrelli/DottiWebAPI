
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
    public class CdeparaController : ControllerBase
    {
        private readonly CdeparaInterface _CadCdepara;
        public CdeparaController(CdeparaInterface CadCdeparaInterface)
        {
            _CadCdepara = CadCdeparaInterface;
        }

        [HttpGet]
        [Route("getallCdepara")]
        [Authorize]
        public ActionResult<CdeparaDTO> GetAllCdeparaAsync()
        {

            var Cdepara = _CadCdepara.GetAllCdepara();

            if (Cdepara.IsOk)
            {
                return Ok(new { Cdepara = Cdepara.Data });
            }
            else
            {
                return BadRequest(new { message = Cdepara.Error });
            }
        }

        [HttpGet]
        [Route("sincronizarContas")]
        [Authorize]
        public ActionResult<CdeparaDTO> sincronizarContas()
        {

            var Cdepara = _CadCdepara.SincronizarContas();

            if (Cdepara.IsOk)
            {
                return Ok(new { Cdepara = Cdepara.IsOk });
            }
            else
            {
                return BadRequest(new { message = Cdepara.Error });
            }
        }

        [HttpPost]
        [Route("cadCdepara")]
        [Authorize]
        public ActionResult<CdeparaDTO> CadastrarCdeparaAsync([FromBody] CdeparaDTO Cdepara)
        {
            if (Cdepara == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadCdepara.CadastrarCdepara(Cdepara);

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
        [Route("updateCdepara")]
        [Authorize]
        public ActionResult UpdateCdeparaAsync([FromBody] CdeparaDTO Cdepara)
        {
            if (Cdepara == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadCdepara.AtualizarCdepara(Cdepara);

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
        [Route("deleteCdepara")]
        [Authorize]
        public ActionResult DeleteCdeparaAsync(int coddepara)
        {
            if (coddepara == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadCdepara.DeletarCdepara(coddepara);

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
