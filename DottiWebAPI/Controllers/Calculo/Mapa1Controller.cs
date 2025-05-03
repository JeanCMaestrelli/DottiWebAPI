
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Service;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class Mapa1Controller : ControllerBase
    {
        private readonly Mapa1Interface _CadMapa1;
        public Mapa1Controller(Mapa1Interface CadMapa1Interface)
        {
            _CadMapa1 = CadMapa1Interface;
        }

        [HttpGet]
        [Route("getallMapa1")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1Async()
        {

            var Mapa1 = _CadMapa1.GetAllMapa1();

            if (Mapa1.IsOk)
            {
                return Ok(new { mapa1 = Mapa1.Data });
            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        [HttpGet]
        [Route("getallMapa1view")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1Async(int codigo)
        {

            var Mapa1 = _CadMapa1.GetAllMapa1(codigo);

            if (Mapa1.IsOk)
            {
                return Ok(new { mapa1 = Mapa1.Data.FirstOrDefault() });
            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        [HttpPost]
        [Route("cadMapa1")]
        [Authorize]
        public ActionResult<Mapa1DTO> CadastrarMapa1Async([FromBody] Mapa1DTO Mapa1)
        {
            if (Mapa1 == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadMapa1.CadastrarMapa1(Mapa1);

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
        [Route("updateMapa1")]
        [Authorize]
        public ActionResult UpdateMapa1Async([FromBody] Mapa1DTO Mapa1)
        {
            if (Mapa1 == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadMapa1.AtualizarMapa1(Mapa1);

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
        [Route("deleteMapa1")]
        [Authorize]
        public ActionResult DeleteMapa1Async(int codigo)
        {
            if (codigo == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadMapa1.DeletarMapa1(codigo);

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
