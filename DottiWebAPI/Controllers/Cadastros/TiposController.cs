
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
    public class TiposController : ControllerBase
    {
        private readonly TiposInterface _CadTipos;
        public TiposController(TiposInterface CadTiposInterface)
        {
            _CadTipos = CadTiposInterface;
        }

        [HttpGet]
        [Route("getallTipos")]
        [Authorize]
        public ActionResult<TiposDTO> GetAllTiposAsync()
        {

            var Tipos = _CadTipos.GetAllTipos();

            if (Tipos.IsOk)
            {
                return Ok(new { tipos = Tipos.Data });
            }
            else
            {
                return BadRequest(new { message = Tipos.Error });
            }
        }

        [HttpPost]
        [Route("cadTipos")]
        [Authorize]
        public ActionResult<TiposDTO> CadastrarTiposAsync([FromBody] TiposDTO Tipos)
        {
            if (Tipos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadTipos.CadastrarTipos(Tipos);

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
        [Route("updateTipos")]
        [Authorize]
        public ActionResult UpdateTiposAsync([FromBody] TiposDTO Tipos)
        {
            if (Tipos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadTipos.AtualizarTipos(Tipos);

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
        [Route("deleteTipos")]
        [Authorize]
        public ActionResult DeleteTiposAsync(int codtipo)
        {
            if (codtipo == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadTipos.DeletarTipos(codtipo);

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
