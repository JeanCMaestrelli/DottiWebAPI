
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Service;
using System.Text;
using DottiWebAPI.Services;
using MySqlX.XDevAPI;
using ClosedXML.Excel;
using System.IO;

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

        [HttpGet]
        [Route("GetAllContasPagarExcel")]
        [Authorize]
        public IActionResult GetAllContasPagarExcel(string datainicial, string datafinal)
        {
            if (string.IsNullOrWhiteSpace(datainicial) || string.IsNullOrWhiteSpace(datafinal))
            {
                return BadRequest(new { message = "Datas inválidas." });
            }

            var capagar = _ContasPagar.GetAllContasPagar(datainicial, datafinal);
            if (!capagar.IsOk || capagar.Data == null || !capagar.Data.Any())
            {
                return NotFound(new { message = "Nenhum dado encontrado para exportação." });
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Contas à Pagar");

                // Criando os cabeçalhos
                var headers = new[]
                {
            "ID", "DELETED", "TITULO", "COD_BANCO", "NOME_BANCO",
            "DTLANCAMENTO", "DTVENCIMENTO", "DTBAIXA", "FORNECEDOR",
            "DOCUMENTO", "CONTA_DRE", "COMPLEMENTO", "VBRUTO",
            "FPAGAMENTO", "CANCELADO", "MOTIVOCANC"
        };

                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cell(1, i + 1).Value = headers[i];
                    worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int linha = 2;

                // Preenchendo os dados na planilha
                foreach (var conta in capagar.Data)
                {
                    worksheet.Cell(linha, 1).Value = conta.ID;
                    worksheet.Cell(linha, 2).Value = conta.DELETED;
                    worksheet.Cell(linha, 3).Value = conta.TITULO;
                    worksheet.Cell(linha, 4).Value = conta.COD_BANCO;
                    worksheet.Cell(linha, 5).Value = conta.NOME_BANCO;
                    worksheet.Cell(linha, 6).Value = conta.DTLANCAMENTO;
                    worksheet.Cell(linha, 7).Value = conta.DTVENCIMENTO;
                    worksheet.Cell(linha, 8).Value = conta.DTBAIXA;
                    worksheet.Cell(linha, 9).Value = conta.FORNECEDOR;
                    worksheet.Cell(linha, 10).Value = conta.DOCUMENTO;
                    worksheet.Cell(linha, 11).Value = conta.CONTADRE; // Certifique-se que é o nome correto
                    worksheet.Cell(linha, 12).Value = conta.COMPLEMENTO;
                    worksheet.Cell(linha, 13).Value = conta.VBRUTO;
                    worksheet.Cell(linha, 14).Value = conta.FPAGAMENTO;
                    worksheet.Cell(linha, 15).Value = conta.CANCELADO;
                    worksheet.Cell(linha, 16).Value = conta.MOTIVOCANC;

                    linha++;
                }

                // Ajustando largura das colunas automaticamente
                worksheet.Columns().AdjustToContents();

                var fileName = $"CPagar.xlsx";
                var filePath = Path.Combine("Report", fileName);
                workbook.SaveAs(filePath);

                try
                {
                    //Verifica se o arquivo existe
                    if (!System.IO.File.Exists(filePath))
                    {
                        return NotFound(new { message = "Arquivo não encontrado no servidor." });
                    }

                    byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                    return File(fileBytes, "application/vnd.ms-excel", fileName);
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Erro ao processar o arquivo: {ex.Message}");
                }

            }
        }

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

        [HttpGet]
        [Route("SetarContaCalculo")]
        [Authorize]
        public async Task<ActionResult<ResponseDto>> SetarContaCalculo(int id, bool setar)
        {
            if (id == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = await _ContasPagar.SetarContaCalculo(id, setar);

            if (retorno.IsOk)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpPost]
        [Route("SetarContaCalculo")]
        [Authorize]
        public async Task<ActionResult<ResponseDto>> SetarContaCalculoList([FromBody] List<CPagarExlcuirDTO> exlcuirDTOs)
        {
            if (exlcuirDTOs == null || exlcuirDTOs.Count == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = await _ContasPagar.SetarContaCalculoList(exlcuirDTOs);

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
        [Route("ExcluirConta")]
        [Authorize]
        public ActionResult<ResponseDto> ExcluirConta(int id)
        {
            if (id == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber a conta a ser excluida." });
            }

            var retorno = _ContasPagar.ExcluirConta(id);

            if (retorno.IsOk)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { message = retorno.Error });
            }
        }

        [HttpPost]
        [Route("CadContasPagar")]
        [Authorize]
        public ActionResult<ResponseDto> CadContasPagar([FromBody] CPagarDTO cpagar)
        {
            if (cpagar == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var res = _ContasPagar.CadContasPagar(cpagar);

            if (res.IsOk)
            {  
                return Ok(); 
            }
            else
            {
                return BadRequest(new { message = res.Error });

            }
        }
    }
}
