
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
    public class CpjController : ControllerBase
    {
        private readonly CpjInterface _CadCpj;
        public CpjController(CpjInterface CadCpjInterface)
        {
            _CadCpj = CadCpjInterface;
        }

        [HttpGet]
        [Route("getallCpj")]
        [Authorize]
        public ActionResult<CpjDTO> GetAllCpjAsync()
        {

            var Cpj = _CadCpj.GetAllCpj();

            if (Cpj.IsOk)
            {
                return Ok(new { cpj = Cpj.Data });
            }
            else
            {
                return BadRequest(new { message = Cpj.Error });
            }
        }

        [HttpGet]
        [Route("getallCpjFillObject")]
        [Authorize]
        public ActionResult<string> getallCpjFillObject()
        {

            var Cpj = _CadCpj.GetAllCpj();

            if (Cpj.IsOk)
            {
                var autocomplete = new List<object>();

                foreach (var cpj in Cpj.Data)
                {
                    autocomplete.Add(new { CPJ = cpj.CPJ, DESCRICAO = cpj.DESCRICAO, CODCPJ = cpj.CODCPJ });

                }

                return Ok(new { cpj = autocomplete });
            }
            else
            {
                return BadRequest(new { message = Cpj.Error });
            }
        }

        [HttpPost]
        [Route("cadCpj")]
        [Authorize]
        public ActionResult<CpjDTO> CadastrarCpjAsync([FromBody] CpjDTO Cpj)
        {
            if (Cpj == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado."});
            }

            var retorno = _CadCpj.CadastrarCpj(Cpj);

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
        [Route("updateCpj")]
        [Authorize]
        public ActionResult UpdateCpjAsync([FromBody] CpjDTO Cpj)
        {
            if (Cpj == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser atualizado." });
            }

            var retorno = _CadCpj.AtualizarCpj(Cpj);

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
        [Route("deleteCpj")]
        [Authorize]
        public ActionResult DeleteCpjAsync(int codcpj)
        {
            if (codcpj == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadCpj.DeletarCpj(codcpj);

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
