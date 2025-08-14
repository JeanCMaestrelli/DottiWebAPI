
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
    public class OutrasReceitasController : ControllerBase
    {
        private readonly OutrasReceitasInterface _CadOutrasReceitas;
        public OutrasReceitasController(OutrasReceitasInterface CadOutrasReceitasInterface)
        {
            _CadOutrasReceitas = CadOutrasReceitasInterface;
        }

        [HttpGet]
        [Route("getallOutrasReceitas")]
        [Authorize]
        public ActionResult<OutrasReceitasDTO> GetAllOutrasReceitasAsync()
        {

            var OutrasReceitas = _CadOutrasReceitas.GetAllOutrasReceitas();

            if (OutrasReceitas.IsOk)
            {
                return Ok(new { cotrec = OutrasReceitas.Data });
            }
            else
            {
                return BadRequest(new { message = OutrasReceitas.Error });
            }
        }

        [HttpPost]
        [Route("cadOutrasReceitas")]
        [Authorize]
        public ActionResult<OutrasReceitasDTO> CadastrarOutrasReceitasAsync([FromBody] OutrasReceitasDTO OutrasReceitas)
        {
            if (OutrasReceitas == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadOutrasReceitas.CadastrarOutrasReceitas(OutrasReceitas);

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
        [Route("updateOutrasReceitas")]
        [Authorize]
        public ActionResult UpdateOutrasReceitasAsync([FromBody] OutrasReceitasDTO OutrasReceitas)
        {
            if (OutrasReceitas == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadOutrasReceitas.AtualizarOutrasReceitas(OutrasReceitas);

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
        [Route("deleteOutrasReceitas")]
        [Authorize]
        public ActionResult DeleteOutrasReceitasAsync(int codot)
        {
            if (codot == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadOutrasReceitas.DeletarOutrasReceitas(codot);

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
