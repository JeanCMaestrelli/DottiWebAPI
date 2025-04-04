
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
    public class BancosController : ControllerBase
    {
        private readonly BancosInterface _CadBancos;
        public BancosController(BancosInterface CadBancosInterface)
        {
            _CadBancos = CadBancosInterface;
        }

        [HttpGet]
        [Route("getallBancos")]
        [Authorize]
        public ActionResult<BancosDTO> GetAllBancosAsync()
        {

            var Bancos = _CadBancos.GetAllBancos();

            if (Bancos.IsOk)
            {
                return Ok(new { bancos = Bancos.Data });
            }
            else
            {
                return BadRequest(new { message = Bancos.Error });
            }
        }

        [HttpPost]
        [Route("cadBancos")]
        [Authorize]
        public ActionResult<BancosDTO> CadastrarBancosAsync([FromBody] BancosDTO Bancos)
        {
            if (Bancos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadBancos.CadastrarBancos(Bancos);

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
        [Route("updateBancos")]
        [Authorize]
        public ActionResult UpdateBancosAsync([FromBody] BancosDTO Bancos)
        {
            if (Bancos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadBancos.AtualizarBancos(Bancos);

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
        [Route("deleteBancos")]
        [Authorize]
        public ActionResult DeleteBancosAsync(int codbanco)
        {
            if (codbanco == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadBancos.DeletarBancos(codbanco);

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
