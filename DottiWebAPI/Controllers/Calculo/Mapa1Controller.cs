
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Service;
using DottiWebAPI.Services;
using FastReport.Export.Image;
using FastReport.Export.PdfSimple;
using FastReport.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using System.Globalization;
using System.Text.RegularExpressions;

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
        [HttpPost]
        [Route("ImprimirMapa")]
        [Authorize]
        public IActionResult ImprimirMapa([FromBody] ImagemRequest request)
        {
            if (string.IsNullOrEmpty(request.Imagem))
                return BadRequest("Imagem não enviada.");

            var filePath = Path.Combine(".\\Report", $"relatorio.png");

            try
            {
                var base64Data = Regex.Replace(request.Imagem, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);

                byte[] imageBytes = Convert.FromBase64String(base64Data);

                System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                byte[] ByteReport;
                var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "MapaGeralReport.frx");
                var arquivoPDF = $"MapaGeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);
                webreport.Report.SetParameterValue("ImagemMapa", filePath);
                webreport.Report.SetParameterValue("Socio", request.Socio);
                webreport.Report.SetParameterValue("Periodo", request.Periodo);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();

                System.IO.File.Delete(filePath);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                System.IO.File.Delete(filePath);
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar imagem: {ex.Message}"
                });
            }
        }
        [HttpGet]
        [Route("FecharMapa")]
        [Authorize]
        public ActionResult<Mapa1DTO> FecharMapa(int codigo,bool fechado,string dtinicial,string dtfinal,string codusuario)
        {

            var mapa = new Mapa1DTO 
            {
                CODIGO = codigo.ToString(),
                DTINICIAL = dtinicial,
                DTFINAL = dtfinal,
                FECHADO = fechado,
                CODUSUARIOALT = codusuario
            };

            var Mapa1 = new ResponseDto();

            if (fechado)
            {
                Mapa1 = _CadMapa1.ReabrirMapa(mapa);
            }
            else
            {
                Mapa1 = _CadMapa1.FecharMapa(mapa);
            }

                

            if (Mapa1.IsOk)
            {
                return Ok();
            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        [HttpGet]
        [Route("GetDetalhesMapa1Excel")]
        [Authorize]
        public IActionResult GetDetalhesMapa1Excel(string datainicial, string datafinal)
        {
            if (string.IsNullOrWhiteSpace(datainicial) || string.IsNullOrWhiteSpace(datafinal))
            {
                return BadRequest(new { message = "Datas inválidas." });
            }

            var contasReceber = Helper.DLookup<CReceberDTO>("HCRECEBER",
                        $"DELETED = 0 and " +
                        $"EMISSAONF >= '{datainicial}' and " +
                        $"EMISSAONF < '{Convert.ToDateTime(datafinal).AddDays(1).ToString("dd/MM/yyyy")}'");

            var CentrosCustoReceitaTotal = contasReceber.ToList();

            using (var workbook = new XLWorkbook())
            {
                // Criando a aba Receita total
                var wsReceitaTotal = workbook.Worksheets.Add("1.1 - RECEITA TOTAL");

                // Criando os cabeçalhos
                var headersReceber = new[]
                {
                    "DOCUMENTO", "TITULO", "NF", "EMISSAONF", "DTVENCIMENTO",
                    "DTBAIXA", "CLIENTE", "CONTADRE",
                    "VBRUTO", "VALOR", "VALORCC", "DESCRICAOCC", "PORCCENTROCUSTO",
                    "COMPLEMENTO", "FPAGAMENTO", "DTCRIACAO", "CODUSUARIOCAD"
                };

                for (int i = 0; i < headersReceber.Length; i++)
                {
                    wsReceitaTotal.Cell(1, i + 1).Value = headersReceber[i];
                    wsReceitaTotal.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int rowReceber = 2;

                foreach (var item in CentrosCustoReceitaTotal)
                {
                    wsReceitaTotal.Cell(rowReceber, 1).Value = item.DOCUMENTO;
                    wsReceitaTotal.Cell(rowReceber, 2).Value = item.TITULO;
                    wsReceitaTotal.Cell(rowReceber, 3).Value = item.NF;
                    wsReceitaTotal.Cell(rowReceber, 4).Value = Formatte(item.EMISSAONF);
                    wsReceitaTotal.Cell(rowReceber, 5).Value = Formatte(item.DTVENCIMENTO);
                    wsReceitaTotal.Cell(rowReceber, 6).Value = Formatte(item.DTBAIXA);
                    wsReceitaTotal.Cell(rowReceber, 7).Value = item.CLIENTE;
                    wsReceitaTotal.Cell(rowReceber, 8).Value = item.CONTA_DRE;
                    wsReceitaTotal.Cell(rowReceber, 9).Value = item.VBRUTO;
                    wsReceitaTotal.Cell(rowReceber, 10).Value = item.VALOR;
                    wsReceitaTotal.Cell(rowReceber, 11).Value = item.VALORCC;
                    wsReceitaTotal.Cell(rowReceber, 12).Value = item.DESCRICAOCC;
                    wsReceitaTotal.Cell(rowReceber, 13).Value = item.PORCCENTROCUSTO;
                    wsReceitaTotal.Cell(rowReceber, 14).Value = item.COMPLEMENTO;
                    wsReceitaTotal.Cell(rowReceber, 15).Value = item.FPAGAMENTO;
                    wsReceitaTotal.Cell(rowReceber, 16).Value = Formatte(item.DTCRIACAO);
                    wsReceitaTotal.Cell(rowReceber, 17).Value = item.CODUSUARIOCAD;

                    rowReceber++;
                }

                // Criando a aba Bloqueio
                var wsBloqueio = workbook.Worksheets.Add("1.2 - BLOQUEIO RECEITA");

                for (int i = 0; i < headersReceber.Length; i++)
                {
                    wsBloqueio.Cell(1, i + 1).Value = headersReceber[i];
                    wsBloqueio.Cell(1, i + 1).Style.Font.Bold = true;
                }


                var lstReceitaBloqueada = Helper.DLookup<CReceberDTO>("HCRECEBER",
                $"DELETED = 0 and CANCELADO = 'NÃO' and " +
                $"(EMISSAONF >= '{datainicial}' and " +
                $"EMISSAONF < '{Convert.ToDateTime(datafinal).AddDays(1).ToString("dd/MM/yyyy")}') and " +
                $"(DTBAIXA IS NULL OR DTBAIXA > '{datafinal}');");

                var CentrosCustoReceitaBloqueada = lstReceitaBloqueada.Where(x => x.CENTROCUSTO != "13").ToList();

                rowReceber = 2;
                foreach (var item in CentrosCustoReceitaBloqueada)
                {
                    wsBloqueio.Cell(rowReceber, 1).Value = item.DOCUMENTO;
                    wsBloqueio.Cell(rowReceber, 2).Value = item.TITULO;
                    wsBloqueio.Cell(rowReceber, 3).Value = item.NF;
                    wsBloqueio.Cell(rowReceber, 4).Value = Formatte(item.EMISSAONF);
                    wsBloqueio.Cell(rowReceber, 5).Value = Formatte(item.DTVENCIMENTO);
                    wsBloqueio.Cell(rowReceber, 6).Value = Formatte(item.DTBAIXA);
                    wsBloqueio.Cell(rowReceber, 7).Value = item.CLIENTE;
                    wsBloqueio.Cell(rowReceber, 8).Value = item.CONTA_DRE;
                    wsBloqueio.Cell(rowReceber, 9).Value = item.VBRUTO;
                    wsBloqueio.Cell(rowReceber, 10).Value = item.VALOR;
                    wsBloqueio.Cell(rowReceber, 11).Value = item.VALORCC;
                    wsBloqueio.Cell(rowReceber, 12).Value = item.DESCRICAOCC;
                    wsBloqueio.Cell(rowReceber, 13).Value = item.PORCCENTROCUSTO;
                    wsBloqueio.Cell(rowReceber, 14).Value = item.COMPLEMENTO;
                    wsBloqueio.Cell(rowReceber, 15).Value = item.FPAGAMENTO;
                    wsBloqueio.Cell(rowReceber, 16).Value = Formatte(item.DTCRIACAO);
                    wsBloqueio.Cell(rowReceber, 17).Value = item.CODUSUARIOCAD;

                    rowReceber++;
                }

                // Criando a aba receitas Liberadas
                var wsReceitasLiberadas = workbook.Worksheets.Add("1.3 - RECEITAS LIBERADAS");
                    
                for (int i = 0; i < headersReceber.Length; i++)
                {
                    wsReceitasLiberadas.Cell(1, i + 1).Value = headersReceber[i];
                    wsReceitasLiberadas.Cell(1, i + 1).Style.Font.Bold = true;
                }


                var lstReceitaLiberada = Helper.DLookup<CReceberDTO>("HCRECEBER",
                            $"DELETED = 0 and CANCELADO = 'NÃO' and " +
                            $"(DTBAIXA >= '{datainicial}' AND DTBAIXA < '{Convert.ToDateTime(datafinal).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $"AND EMISSAONF < '{datainicial}'" +
                            $"");

                var CalcReceitaLiberada = lstReceitaLiberada.Where(x => x.CENTROCUSTO != "13").Sum(x => Convert.ToDecimal(x.VALORCC, CultureInfo.InvariantCulture));

                var CentrosCustoReceitaLiberada = lstReceitaLiberada.Where(x => x.CENTROCUSTO != "13").ToList();

                rowReceber = 2;
                foreach (var item in CentrosCustoReceitaLiberada)
                {
                    wsReceitasLiberadas.Cell(rowReceber, 1).Value = item.DOCUMENTO;
                    wsReceitasLiberadas.Cell(rowReceber, 2).Value = item.TITULO;
                    wsReceitasLiberadas.Cell(rowReceber, 3).Value = item.NF;
                    wsReceitasLiberadas.Cell(rowReceber, 4).Value = Formatte(item.EMISSAONF);
                    wsReceitasLiberadas.Cell(rowReceber, 5).Value = Formatte(item.DTVENCIMENTO);
                    wsReceitasLiberadas.Cell(rowReceber, 6).Value = Formatte(item.DTBAIXA); ;
                    wsReceitasLiberadas.Cell(rowReceber, 7).Value = item.CLIENTE;
                    wsReceitasLiberadas.Cell(rowReceber, 8).Value = item.CONTA_DRE;
                    wsReceitasLiberadas.Cell(rowReceber, 9).Value = item.VBRUTO;
                    wsReceitasLiberadas.Cell(rowReceber, 10).Value = item.VALOR;
                    wsReceitasLiberadas.Cell(rowReceber, 11).Value = item.VALORCC;
                    wsReceitasLiberadas.Cell(rowReceber, 12).Value = item.DESCRICAOCC;
                    wsReceitasLiberadas.Cell(rowReceber, 13).Value = item.PORCCENTROCUSTO;
                    wsReceitasLiberadas.Cell(rowReceber, 14).Value = item.COMPLEMENTO;
                    wsReceitasLiberadas.Cell(rowReceber, 15).Value = item.FPAGAMENTO;
                    wsReceitasLiberadas.Cell(rowReceber, 16).Value = Formatte(item.DTCRIACAO);
                    wsReceitasLiberadas.Cell(rowReceber, 17).Value = item.CODUSUARIOCAD;

                    rowReceber++;
                }



                // Criando a aba Repasse
                var CentrosCustoRepasse = CentrosCustoReceitaTotal.Where(x => x.CENTROCUSTO == "13").ToList();

                var wsRepasse = workbook.Worksheets.Add("1.4 - REPASSE DE HONORARIO");

                for (int i = 0; i < headersReceber.Length; i++)
                {
                    wsRepasse.Cell(1, i + 1).Value = headersReceber[i];
                    wsRepasse.Cell(1, i + 1).Style.Font.Bold = true;
                }

                rowReceber = 2;
                foreach (var item in CentrosCustoRepasse)
                {
                    wsRepasse.Cell(rowReceber, 1).Value = item.DOCUMENTO;
                    wsRepasse.Cell(rowReceber, 2).Value = item.TITULO;
                    wsRepasse.Cell(rowReceber, 3).Value = item.NF;
                    wsRepasse.Cell(rowReceber, 4).Value = Formatte(item.EMISSAONF);
                    wsRepasse.Cell(rowReceber, 5).Value = Formatte(item.DTVENCIMENTO);
                    wsRepasse.Cell(rowReceber, 6).Value = Formatte(item.DTBAIXA);
                    wsRepasse.Cell(rowReceber, 7).Value = item.CLIENTE;
                    wsRepasse.Cell(rowReceber, 8).Value = item.CONTA_DRE;
                    wsRepasse.Cell(rowReceber, 9).Value = item.VBRUTO;
                    wsRepasse.Cell(rowReceber, 10).Value = item.VALOR;
                    wsRepasse.Cell(rowReceber, 11).Value = item.VALORCC;
                    wsRepasse.Cell(rowReceber, 12).Value = item.DESCRICAOCC;
                    wsRepasse.Cell(rowReceber, 13).Value = item.PORCCENTROCUSTO;
                    wsRepasse.Cell(rowReceber, 14).Value = item.COMPLEMENTO;
                    wsRepasse.Cell(rowReceber, 15).Value = item.FPAGAMENTO;
                    wsRepasse.Cell(rowReceber, 16).Value = Formatte(item.DTCRIACAO);
                    wsRepasse.Cell(rowReceber, 17).Value = item.CODUSUARIOCAD;

                    rowReceber++;
                }

                var lstContasPagar = Helper.DLookup<CPagarDTO>("HCPAGAR",
                            $"DELETED = 0 AND CANCELADO = 'NÃO' AND " +
                            $"(DTVENCIMENTO >= '{datainicial}' AND DTVENCIMENTO < '{Convert.ToDateTime(datafinal).AddDays(1).ToString("dd/MM/yyyy")}') " +
                            $"AND (COD_BANCO = 3 OR COD_BANCO = 4) AND EXCLUIRCALCULO = 0;");

                // Criando a aba "CPagar"
                var worksheetPagar = workbook.Worksheets.Add("4 - CUSTO TOTAL");

                // Cabeçalhos da aba CPagar
                var headersPagar = new string[]
                {
                    "ID", "TITULO", "NOME_BANCO", "DTVENCIMENTO","DTBAIXA", 
                    "FORNECEDOR", "CONTADRE", "VBRUTO","COMPLEMENTO","FPAGAMENTO", "DOCUMENTO"
                };

                for (int i = 0; i < headersPagar.Length; i++)
                {
                    worksheetPagar.Cell(1, i + 1).Value = headersPagar[i];
                    worksheetPagar.Cell(1, i + 1).Style.Font.Bold = true;
                }

                int rowPagar = 2;
                foreach (var item in lstContasPagar)
                {
                    worksheetPagar.Cell(rowPagar, 1).Value = item.ID;
                    worksheetPagar.Cell(rowPagar, 2).Value = item.TITULO;
                    worksheetPagar.Cell(rowPagar, 3).Value = item.NOME_BANCO;
                    worksheetPagar.Cell(rowPagar, 4).Value = Formatte(item.DTVENCIMENTO);
                    worksheetPagar.Cell(rowPagar, 5).Value = Formatte(item.DTBAIXA);
                    worksheetPagar.Cell(rowPagar, 6).Value = item.FORNECEDOR;
                    worksheetPagar.Cell(rowPagar, 7).Value = item.CONTA_DRE;
                    worksheetPagar.Cell(rowPagar, 8).Value = item.VBRUTO;
                    worksheetPagar.Cell(rowPagar, 9).Value = item.COMPLEMENTO;
                    worksheetPagar.Cell(rowPagar, 10).Value = item.FPAGAMENTO;
                    worksheetPagar.Cell(rowPagar, 11).Value = item.DOCUMENTO;

                    rowPagar++;
                }

                // Ajusta as colunas
                wsReceitaTotal.Columns().AdjustToContents();
                wsBloqueio.Columns().AdjustToContents();
                wsReceitasLiberadas.Columns().AdjustToContents();
                worksheetPagar.Columns().AdjustToContents();
                wsRepasse.Columns().AdjustToContents();

                var fileName = $"DetalhesMapa1.xlsx";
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
        [Route("getallMapa1")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1Async(string datainicial, string datafinal)
        {

            var Mapa1 = _CadMapa1.GetAllMapa1(datainicial, datafinal);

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
            //byte[] ByteReport;
            var Mapa1 = _CadMapa1.GetAllMapa1(codigo);

            if (Mapa1.IsOk)
            {
                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                var Totaisdist2Socios = Mapa1.Data.FirstOrDefault()?.DISTRIB2.ToList();
                var Totaisdist2SociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIB2CC.GroupBy(x => x.CODNUCLEO).ToList();

                var Nucleos = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO)
                    .Select(g=> new 
                    {
                        CODNUCLEO = g.Key,
                        NUCLEO = g.FirstOrDefault()?.NUCLEO ?? "SEM DESCRIÇÃO",
                    }).ToList();

                var NucleosHeader = Nucleos.Select(item => new
                {
                    CODNUCLEO = item.CODNUCLEO,
                    NUCLEO = item.NUCLEO.Contains("ESPECIAL") ? "ESPECIAL" : "NORMAL"
                }).ToList();


                var Relatorio = new List<RelatorioMapa1>();
                var LinhaRelat = new RelatorioMapa1();

                foreach (var t in TotaisSeparadosCgerencial)
                {
                    LinhaRelat.CODIGO = t.CODIGO;
                    LinhaRelat.CGERENCIAL = t.CGERENCIAL;
                    LinhaRelat.HISTORICO = string.IsNullOrEmpty(t.CODIMPOSTO) ? t.DESCRICAO : t.IMPOSTO;
                    LinhaRelat.PARTICF = string.IsNullOrEmpty(t.PARTICF) || t.PARTICF == "0,00" ? "" : t.PARTICF;
                    LinhaRelat.VALORFORMAT = t.VALORFORMAT;

                    foreach (var cc in CCustoSeparadosNucleo)
                    {
                        var LinhaCC = new RelatorioCentrosCustoDTO();
                        var nucleo = cc.Where(x => x.CGERENCIAL == LinhaRelat.CGERENCIAL);
                        if (nucleo.Any())
                        {
                            if(!string.IsNullOrEmpty(t.CODIMPOSTO))
                            {
                                var imposto = nucleo.Where(x => x.CODIMPOSTO == t.CODIMPOSTO);
                                foreach (var c in imposto)
                                {
                                    LinhaCC.CODIGO = c.CODIGO;
                                    LinhaCC.CGERENCIAL = LinhaRelat.CGERENCIAL;
                                    LinhaCC.NUCLEO = c.NUCLEO;
                                    LinhaCC.IMPOSTO = c.IMPOSTO;
                                    LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                    LinhaCC.PORCENTF = c.PORCENTF;

                                    LinhaRelat.CENTROSCUSTO.Add(LinhaCC);

                                    LinhaCC = new RelatorioCentrosCustoDTO();
                                }
                            }
                            else
                            {
                                foreach (var c in nucleo)
                                {
                                    LinhaCC.CGERENCIAL = LinhaRelat.CGERENCIAL;
                                    LinhaCC.NUCLEO = c.NUCLEO;
                                    LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                    LinhaCC.PORCENTF = c.PORCENTF;

                                    LinhaRelat.CENTROSCUSTO.Add(LinhaCC);

                                    LinhaCC = new RelatorioCentrosCustoDTO();
                                }
                            }
                        }
                        else
                        {
                            LinhaRelat.CENTROSCUSTO.Add(LinhaCC);
                        }
                    }
                    
                    Relatorio.Add(LinhaRelat);

                    LinhaRelat = new RelatorioMapa1();

                }

                var RelatorioDist = new List<RelatorioDistMapa1>();
                var LinhaRelatDist = new RelatorioDistMapa1();

                foreach (var t in TotaisdistSocios)
                {
                    LinhaRelatDist.CODIGO = t.CODIGO.ToString();
                    LinhaRelatDist.CODSOCIO = t.CODSOCIO.ToString();
                    LinhaRelatDist.GRUPO = t.GRUPO.ToString();
                    LinhaRelatDist.SOCIO = t.NOME.ToString();
                    LinhaRelatDist.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDist.VALORFORMAT = t.VALORFORMAT;

                    foreach (var cc in TotaisdistSociosCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDist.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = c.PORCENTF;

                                LinhaRelatDist.CENTROSCUSTO.Add(LinhaCC);

                                LinhaCC = new RelatorioDistCentrosCustoDTO();
                            }
                        }
                        else
                        {
                            LinhaRelatDist.CENTROSCUSTO.Add(LinhaCC);
                        }
                    }

                    RelatorioDist.Add(LinhaRelatDist);

                    LinhaRelatDist = new RelatorioDistMapa1();

                }

                var RelatorioDist2 = new List<RelatorioDistMapa1>();
                var LinhaRelatDist2 = new RelatorioDistMapa1();

                foreach (var t in Totaisdist2Socios)
                {

                    //if(t.NOME == "PEDRO GALLOTTI")
                    //{
                    //    continue;
                    //}

                    LinhaRelatDist2.CODIGO = t.CODIGO.ToString();
                    LinhaRelatDist2.CODSOCIO = t.CODSOCIO.ToString();
                    LinhaRelatDist2.GRUPO = t.GRUPO.ToString();
                    LinhaRelatDist2.SOCIO = t.NOME.ToString();
                    LinhaRelatDist2.VALORFORMAT = t.VALORFORMAT;

                    foreach (var cc in Totaisdist2SociosCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDist2.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = c.PORCENTF;

                                LinhaRelatDist2.CENTROSCUSTO.Add(LinhaCC);

                                LinhaCC = new RelatorioDistCentrosCustoDTO();
                            }
                        }
                        else
                        {
                            LinhaRelatDist2.CENTROSCUSTO.Add(LinhaCC);
                        }
                    }

                    RelatorioDist2.Add(LinhaRelatDist2);

                    LinhaRelatDist2 = new RelatorioDistMapa1();

                }

                //RelatorioDist2 = new List<RelatorioDistMapa1>();

                return Ok(new { mapa1 = Relatorio , distrib = RelatorioDist, distrib2 = RelatorioDist2, nucleos = Nucleos, nucleosheader = NucleosHeader });

                /*var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "Mapa1Report.frx");
                var arquivoPDF = $"Mapa1-{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}.jpg";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Mapa1.Data.FirstOrDefault().TOTAIS, "LstReceitasTotais", 10, true);

                webreport.Report.Save(arquivoReport);

                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();

                ImageExport image = new ImageExport();
                image.ImageFormat = ImageExportFormat.Jpeg;
                image.JpegQuality = 90; // Ajustar a qualidade da imagem
                image.Resolution = 100; // Definir a resolução
                image.SeparateFiles = false;

                webreport.Report.Export(image, stream);

                stream.Flush();

                ByteReport = stream.ToArray();

                System.IO.File.WriteAllBytes(Path.Combine(".\\Report", arquivoPDF), ByteReport);
                System.IO.File.Delete(Path.Combine(".\\Report", arquivoPDF));*/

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

        private string Formatte(string date)
        {
            if(string.IsNullOrEmpty(date))
            {
                return "";
            }

            DateTime data = Convert.ToDateTime(date, new CultureInfo("en-US"));
            string dataFormatada = data.ToString("dd/MM/yyyy");
            return dataFormatada;

        }
    }



}
