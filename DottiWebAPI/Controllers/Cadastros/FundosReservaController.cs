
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
    public class FundosReservaController : ControllerBase
    {
        private readonly FundosReservaInterface _CadFundosReserva;
        public FundosReservaController(FundosReservaInterface CadFundosReservaInterface)
        {
            _CadFundosReserva = CadFundosReservaInterface;
        }

        [HttpGet]
        [Route("getallFundosReserva")]
        [Authorize]
        public ActionResult<FundosReservaDTO> GetAllFundosReservaAsync()
        {

            var FundosReserva = _CadFundosReserva.GetAllFundosReserva();

            if (FundosReserva.IsOk)
            {
                return Ok(new { fundosreserva = FundosReserva.Data });
            }
            else
            {
                return BadRequest(new { message = FundosReserva.Error });
            }
        }

        [HttpPost]
        [Route("cadFundosReserva")]
        [Authorize]
        public ActionResult<FundosReservaDTO> CadastrarFundosReservaAsync([FromBody] FundosReservaDTO FundosReserva)
        {
            if (FundosReserva == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadFundosReserva.CadastrarFundosReserva(FundosReserva);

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
        [Route("updateFundosReserva")]
        [Authorize]
        public ActionResult UpdateFundosReservaAsync([FromBody] FundosReservaDTO FundosReserva)
        {
            if (FundosReserva == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadFundosReserva.AtualizarFundosReserva(FundosReserva);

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
        [Route("deleteFundosReserva")]
        [Authorize]
        public ActionResult DeleteFundosReservaAsync(int codretencao)
        {
            if (codretencao == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadFundosReserva.DeletarFundosReserva(codretencao);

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
