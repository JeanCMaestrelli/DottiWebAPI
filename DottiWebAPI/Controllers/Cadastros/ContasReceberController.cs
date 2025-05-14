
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
    public class ContasReceberController : ControllerBase
    {
        private readonly ContasReceberInterface _ContasReceber;
        public ContasReceberController(ContasReceberInterface CadCPagaReceberInterface)
        {
            _ContasReceber = CadCPagaReceberInterface;
        }

        [HttpGet]
        [Route("sincReceber")]
        [Authorize]
        public ActionResult<ResponseDto> SincReceber(string datainicial, string datafinal)
        {
            if (datainicial == null || datafinal == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = _ContasReceber.SincReceber(datainicial, datafinal);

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
        //[Route("GetAllContasReceber")]
        //[Authorize]
        //public ActionResult<ResponseDto> GetAllContasReceber()
        //{
        //    var retorno = _ContasReceber.GetAllContasReceber();

        //    if (retorno.IsOk)
        //    {
        //        return Ok(new { contasreceber = retorno.Data });
        //    }
        //    else
        //    {
        //        return BadRequest(new { message = retorno.Error });
        //    }
        //}

        [HttpGet]
        [Route("GetAllContasReceber")]
        [Authorize]
        public ActionResult<ResponseDto> GetAllContasReceber(string datainicial, string datafinal)
        {
            if (datainicial == null || datafinal == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = _ContasReceber.GetAllContasReceber(datainicial, datafinal);

            if (retorno.IsOk)
            {
                return Ok(new { contasreceber = retorno.Data });
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }
    }
}
