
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
    public class GruposController : ControllerBase
    {
        private readonly GruposInterface _CadGrupos;
        public GruposController(GruposInterface CadGruposInterface)
        {
            _CadGrupos = CadGruposInterface;
        }

        [HttpGet]
        [Route("getallGrupos")]
        [Authorize]
        public ActionResult<GruposDTO> GetAllGruposAsync()
        {

            var Grupos = _CadGrupos.GetAllGrupos();

            if (Grupos.IsOk)
            {
                return Ok(new { Grupos = Grupos.Data });
            }
            else
            {
                return BadRequest(new { message = Grupos.Error });
            }
        }

        [HttpPost]
        [Route("cadGrupos")]
        [Authorize]
        public ActionResult<GruposDTO> CadastrarGruposAsync([FromBody] GruposDTO Grupos)
        {
            if (Grupos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadGrupos.CadastrarGrupos(Grupos);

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
        [Route("updateGrupos")]
        [Authorize]
        public ActionResult UpdateGruposAsync([FromBody] GruposDTO Grupos)
        {
            if (Grupos == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadGrupos.AtualizarGrupos(Grupos);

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
        [Route("deleteGrupos")]
        [Authorize]
        public ActionResult DeleteGruposAsync(int codgrupo)
        {
            if (codgrupo == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadGrupos.DeletarGrupos(codgrupo);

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
