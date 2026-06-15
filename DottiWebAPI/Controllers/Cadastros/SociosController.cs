

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Service;
using FastReport.Web;
using FastReport.Export.PdfSimple;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class SociosController : ControllerBase
    {
        private readonly SociosInterface _CadSocios;
        public SociosController(SociosInterface CadSociosInterface)
        {
            _CadSocios = CadSociosInterface;
        }

        [HttpGet]
        [Route("getallSocios")]
        [Authorize]
        public ActionResult<SociosDTO> GetAllSociosAsync()
        {
            var Socios = _CadSocios.GetAllSocios();

            if (Socios.IsOk)
            {
                return Ok(new { Socios = Socios.Data });
            }
            else
            {
                return BadRequest(new { message = Socios.Error });
            }
        }

        [HttpGet]
        [Route("getallSociosLegado")]
        [Authorize]
        public ActionResult<SociosDTO> GetAllSociosLegadoAsync()
        {
            var Socios = _CadSocios.GetAllSociosLegado();

            if (Socios.IsOk)
            {
                return Ok(new { Socios = Socios.Data });
            }
            else
            {
                return BadRequest(new { message = Socios.Error });
            }
        }

        [HttpGet]
        [Route("ReportCadSocios")]
        public IActionResult ReportCadSocios()
        {
            var Socios = _CadSocios.GetAllSocios();

            if (Socios.IsOk)
            {
                var partcip = _CadSocios.getallParticipacoes();

                if (partcip.IsOk)
                {
                    byte[] ByteReport;
                    var webreport = new WebReport();
                    var arquivoReport = Path.Combine(".\\Report", "SociosReport.frx");
                    var arquivoPDF = $"SociosReport-{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}.pdf";
                    webreport.Report.Load(arquivoReport);
                    webreport.Report.Dictionary.RegisterBusinessObject(Socios.Data, "LstSocios", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(partcip.Data, "LstPartic", 10, true);
                    webreport.Report.Save(arquivoReport);
                    webreport.Report.Prepare();

                    using MemoryStream stream = new MemoryStream();
                    webreport.Report.Export(new PDFSimpleExport(), stream);
                    stream.Flush();
                    ByteReport = stream.ToArray();

                    return File(ByteReport, "application/pdf", arquivoPDF, true);
                }
                
                return Ok(new { Socios = Socios.Data });
            }
            else
            {
                return BadRequest(new { message = Socios.Error });
            }
        }

        [HttpGet]
        [Route("getallParticipacoes")]
        [Authorize]
        public ActionResult<SociosDTO> getallParticipacoes(int CODSOCIO)
        {
            var participacao = _CadSocios.getallParticipacoes(CODSOCIO);

            if (participacao.IsOk)
            {
                return Ok(new { participacao = participacao.Data });
            }
            else
            {
                return BadRequest(new { message = participacao.Error });
            }
        }

        [HttpGet]
        [Route("getallHParticipacoes")]
        [Authorize]
        public ActionResult<HParticipacaoDTO> getallHParticipacoes(int CODSOCIO)
        {
            var participacao = _CadSocios.getallHParticipacoes(CODSOCIO);

            if (participacao.IsOk)
            {
                return Ok(new { hparticipacao = participacao.Data });
            }
            else
            {
                return BadRequest(new { message = participacao.Error });
            }
        }

        [HttpPost]
        [Route("cadSocios")]
        [Authorize]
        public ActionResult<SociosDTO> CadastrarSociosAsync([FromBody] SociosDTO Socios)
        {
            if (Socios == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o sócio a ser cadastrado." });
            }

            var retorno = _CadSocios.CadastrarSocios(Socios);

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
        [Route("updateSocios")]
        [Authorize]
        public ActionResult<SociosDTO> UpdateSociosAsync([FromBody] SociosDTO Socios)
        {
            if (Socios == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o sócio a ser atualizado." });
            }

            var retorno = _CadSocios.AtualizarSocios(Socios);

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
        [Route("deleteSocios")]
        [Authorize]
        public ActionResult<SociosDTO> DeleteSociosAsync(string codSocio)
        {
            if (codSocio == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o sócio a ser excluido." });
            }

            var retorno = _CadSocios.DeletarSocios(codSocio);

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
