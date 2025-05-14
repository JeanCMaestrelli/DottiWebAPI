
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
    public class ContasPagarController : ControllerBase
    {
        private readonly ContasPagarInterface _ContasPagar;
        public ContasPagarController(ContasPagarInterface CadCPagaReceberInterface)
        {
            _ContasPagar = CadCPagaReceberInterface;
        }

        [HttpGet]
        [Route("sincPagar")]
        [Authorize]
        public ActionResult<ResponseDto> SincPagar(string datainicial, string datafinal)
        {
            if (datainicial == null || datafinal == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _ContasPagar.SincPagar(datainicial, datafinal);

            if (retorno.IsOk)
            {
                return Ok(retorno);
            }
            else 
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        //[HttpGet]
        //[Route("GetAllContasPagar")]
        //[Authorize]
        //public ActionResult<ResponseDto> GetAllContasPagar()
        //{
        //    var retorno = _ContasPagar.GetAllContasPagar();

        //    if (retorno.IsOk)
        //    {
        //        return Ok(new { contaspagar = retorno.Data });
        //    }
        //    else
        //    {
        //        return BadRequest(new { message = retorno.Error });
        //    }
        //}

        [HttpGet]
        [Route("GetAllContasPagar")]
        [Authorize]
        public ActionResult<ResponseDto> GetAllContasPagar(string datainicial, string datafinal)
        {
            if (datainicial == null || datafinal == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = _ContasPagar.GetAllContasPagar(datainicial, datafinal);

            if (retorno.IsOk)
            {
                return Ok(new { contaspagar = retorno.Data });
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

    }
}
