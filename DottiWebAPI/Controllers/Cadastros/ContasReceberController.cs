using ClosedXML.Excel;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
        [Route("SetarContaCalculoRC")]
        [Authorize]
        public ActionResult<ResponseDto> SetarContaCalculo(int id, bool setar)
        {
            if (id == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = _ContasReceber.SetarContaCalculo(id, setar);

            if (retorno.IsOk)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpGet]
        [Route("ExcluirContaRC")]
        [Authorize]
        public ActionResult<ResponseDto> ExcluirConta(int id)
        {
            if (id == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber a conta a ser excluida." });
            }

            var retorno = _ContasReceber.ExcluirConta(id);

            if (retorno.IsOk)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpGet]
        [Route("GetAllContasReceberExcel")]
        [Authorize]
        public IActionResult GetAllContasReceberExcel(string datainicial, string datafinal)
        {
            if (string.IsNullOrWhiteSpace(datainicial) || string.IsNullOrWhiteSpace(datafinal))
            {
                return BadRequest(new { message = "Datas inválidas." });
            }

            var careceber = _ContasReceber.GetAllContasReceber(datainicial, datafinal);
            if (!careceber.IsOk || careceber.Data == null || !careceber.Data.Any())
            {
                return NotFound(new { message = "Nenhum dado encontrado para exportação." });
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Contas a Receber");

                // Criando os cabeçalhos
                var headers = new[]
                {
                    "DOCUMENTO", "TITULO", "NF", "EMISSAONF", "DTVENCIMENTO",
                    "DTBAIXA", "CLIENTE", "CONTADRE",
                    "VBRUTO", "VALOR", "VALORCC", "DESCRICAOCC", "PORCCENTROCUSTO",
                    "COMPLEMENTO", "FPAGAMENTO", "DTCRIACAO", "CODUSUARIOCAD"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int linha = 2;

                // Preenchendo os dados na planilha
                foreach (var conta in careceber.Data)
                {
                    worksheet.Cell(linha, 1).Value = conta.DOCUMENTO;
                    worksheet.Cell(linha, 2).Value = conta.TITULO;
                    worksheet.Cell(linha, 3).Value = conta.NF;
                    worksheet.Cell(linha, 4).Value = conta.EMISSAONF;
                    worksheet.Cell(linha, 5).Value = conta.DTVENCIMENTO;
                    worksheet.Cell(linha, 6).Value = conta.DTBAIXA;
                    worksheet.Cell(linha, 7).Value = conta.CLIENTE;
                    worksheet.Cell(linha, 8).Value = conta.CONTADRE;
                    worksheet.Cell(linha, 9).Value = conta.VBRUTO;
                    worksheet.Cell(linha, 10).Value = conta.VALOR;
                    worksheet.Cell(linha, 11).Value = conta.VALORCC;
                    worksheet.Cell(linha, 12).Value = conta.DESCRICAOCC;
                    worksheet.Cell(linha, 13).Value = conta.PORCCENTROCUSTO;
                    worksheet.Cell(linha, 14).Value = conta.COMPLEMENTO;
                    worksheet.Cell(linha, 15).Value = conta.FPAGAMENTO;
                    worksheet.Cell(linha, 16).Value = conta.DTCRIACAO;
                    worksheet.Cell(linha, 17).Value = conta.CODUSUARIOCAD;

                    linha++;
                }

                worksheet.Columns().AdjustToContents();

                var fileName = $"ContasReceber_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                var filePath = Path.Combine("Report", fileName);
                workbook.SaveAs(filePath);

                try
                {
                    if (!System.IO.File.Exists(filePath))
                    {
                        return NotFound(new { message = "Arquivo não encontrado no servidor." });
                    }

                    byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
                    return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Erro ao processar o arquivo: {ex.Message}");
                }
            }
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

        [HttpPost]
        [Route("UpdateContasReceber")]
        [Authorize]
        public ActionResult<ResponseDto> UpdateContasReceber([FromBody] CReceberDTO cpagar)
        {
            if (cpagar == null || cpagar.ID == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber a conta a ser atualizada." });
            }

            var res = _ContasReceber.UpdateContasReceber(cpagar);

            if (res.IsOk)
            {
                return Ok(res);
            }

            return BadRequest(new { message = res.Error });
        }
    }
}
