

using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Services;
using FastReport.Export.PdfSimple;
using FastReport.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class MapaIndController : ControllerBase
    {
        private readonly MapaIndInterface _CadMapaInd;
        private readonly EmailService _emailService;
        private readonly SociosInterface _socios;
        private readonly PdfService _pdfService;
        private readonly WhatsappService _whatsappService;

        public MapaIndController(MapaIndInterface CadMapa1Interface, EmailService emailService, SociosInterface socios, PdfService pdfService, WhatsappService whatsappService)
        {
            _CadMapaInd = CadMapa1Interface;
            _emailService = emailService;
            _socios = socios;
            _pdfService = pdfService;
            _whatsappService = whatsappService;
        }


        //####################################################### RELATÓRIO #########################################################
        [HttpGet]
        [Route("getallMapaIndView")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetMapaInd(int codigo,int codsocio)
        {
            //byte[] ByteReport;
            var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);

            var M = Mapa1.Data.FirstOrDefault().MAPA1;

            if (Mapa1.IsOk)
            {
                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                var Nucleos = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO)
                    .Select(g => new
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
                            if (!string.IsNullOrEmpty(t.CODIMPOSTO))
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
                    LinhaRelatDist.ORIGEM = t.ORIGEM.ToString();
                    LinhaRelatDist.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDist.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDist.VALOR = t.TOTAIS;
                    LinhaRelatDist.ADIANTAMENTO = t.ADIANTAMENTO;

                    foreach (var cc in TotaisdistSociosCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO && x.ORIGEM == t.ORIGEM);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDist.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = t.ORIGEM != "TOTAL" ? c.PORCENTF : "0,00";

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

                var Adiant = new List<AdiantamentosDTO>();

                if (RelatorioDist.FirstOrDefault().ADIANTAMENTO == 1)
                {
                    Adiant = Helper.DLookup<AdiantamentosDTO>($@"SELECT 
                            CODADIANTAMENTO,
                            CODSOCIO,
                            MOTIVO,
                            REPLACE(FORMAT(VALOR, 'N2', 'pt-BR'), 'R$', '') AS VALOR,
                            VALOR as VALORD,
                            CONVERT(varchar, DATA, 103) AS DATA,
                            CODUSUARIOCAD,
                            CONVERT(varchar, DTCRIACAO, 103) AS DTCRIACAO,
                            CODUSUARIOALT,
                            CONVERT(varchar, DTALTERACAO, 103) AS DTALTERACAO
                        FROM CADIANTAMENTOS
                        " +
                        $"where CODSOCIO = '{RelatorioDist.FirstOrDefault().CODSOCIO}' AND " +
                        $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                    if (Adiant.Count() > 0)
                    {
                        foreach (var v in RelatorioDist.Where(x => x.ORIGEM == "TOTAL"))
                        {
                            v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);
                            v.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR"));
                        }
                    }
                }

                return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, nucleos = Nucleos, nucleosheader = NucleosHeader });

            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }


        //####################################################### PDF E EMAIL #########################################################
        [HttpGet]
        [Route("EnviarEmailRelatorio")]
        [Authorize]
        public ActionResult<Mapa1DTO> EnviarEmailRelatorio(int codmapa, int codsocio, string periodo)
        {
            var Socios = _socios.GetSocio(codsocio);
            if (Socios.IsOk)
            {
               var email = Socios.Data.FirstOrDefault()?.EMAIL;
                if (string.IsNullOrEmpty(email))
                {
                    return BadRequest(new { message = "Email não cadastrado para o sócio." });
                }
            }
            else
            {
                return BadRequest(new { message = Socios.Error });
            }


            var pdfService = _pdfService.gerarArquivoPdfServidor(codmapa, codsocio, Socios.Data.FirstOrDefault()?.NOME.Replace(" ","_"), periodo);

            if (Socios.IsOk && pdfService.IsOk)
            {

                string? pdf = pdfService.Data.FirstOrDefault();

                string[] atach = pdf != null ? new[] { pdf } : Array.Empty<string>();

                var to = Socios.Data.FirstOrDefault().EMAIL;

                var body = $"Segue em anexo o relatório referente a {periodo}";

                var envio = _emailService.SendEmail("", to, $"Relatório de Distribuição {Socios.Data.FirstOrDefault().NOME} {periodo}", body, atach);

                System.IO.File.Delete(pdf);

                if (envio.IsOk)
                {
                    return Ok(new { message = "Email enviado com sucesso!" });
                }
                else
                {
                    return BadRequest(new { message = envio.Error });
                }
            }
            else
            {
                return BadRequest(new { message = Socios.Error + "\n\n" + pdfService.Error });
            }
        }

        [HttpGet]
        [Route("EnviarWhatsappRelatorio")]
        [Authorize]
        public ActionResult<Mapa1DTO> EnviarWhatsappRelatorio(int codmapa, int codsocio, string periodo)
        {
            string? whats = "";
            var Socios = _socios.GetSocio(codsocio);
            if (Socios.IsOk)
            {
                whats = Socios.Data.FirstOrDefault()?.WHATSAPP;
                if(string.IsNullOrEmpty(whats))
                {
                    return BadRequest(new { message = $"Whatsapp não cadastrado para o sócio {Socios.Data.FirstOrDefault()?.NOME}." });
                }
            }
            else
            {
                return BadRequest(new { message = Socios.Error });
            }

            var pdfService = _pdfService.gerarArquivoPdfBytes(codmapa, codsocio);

            if(pdfService.IsOk)
            {
                var pdf = pdfService.Data.FirstOrDefault();
                if (pdf == 0)
                {
                    return BadRequest(new { message = "Erro ao gerar o PDF." });
                }
            }
            else
            {
                return BadRequest(new { message = pdfService.Error });
            }

            if (Socios.IsOk && pdfService.IsOk)
            {

                var envioWhatsapp = _whatsappService.EnviarPdfWhatsapp(pdfService.Data.ToList(), whats,
                    $"Segue relatório referente a {periodo}",
                    $"RELATORIO_{Socios.Data.FirstOrDefault()?.NOME.Replace(" ","_")}_{periodo}.pdf");


                if (envioWhatsapp.IsOk)
                {
                    return Ok(new { message = "Whatsapp enviado com sucesso!" });
                }
                else
                {
                    return BadRequest(new { message = envioWhatsapp.Error });
                }
            }
            else
            {
                return BadRequest(new { message = Socios.Error + "\n\n" + pdfService.Error });
            }
        }


        [HttpGet]
        [Route("ExportarPdfDistInd")]
        [Authorize]
        public ActionResult<Mapa1DTO> ExportarPdfDistInd(int codigo, int codsocio)
        {
            try
            {
                var Socios = _socios.GetSocio(codsocio);
                if (!Socios.IsOk)
                {
                    return BadRequest(new { message = Socios.Error });
                }

                var arquivo = _pdfService.gerarArquivoPdfBytes(codigo, codsocio);
                if(arquivo.IsOk)
                {
                    byte[] ByteReport = arquivo.Data.ToArray();
                    var arquivoPDF = $"RELATORIO_{Socios.Data.FirstOrDefault().NOME.Replace(" ", "_")}_{DateTime.Now:MM-yyyy}.pdf";
                    return File(ByteReport, "application/pdf", arquivoPDF, true);
                }
                else
                {
                    return BadRequest(new { message = arquivo.Error });
                }
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }


        [HttpPost]
        [Route("ExportarPdfAgrupado")]
        [Authorize]
        public ActionResult<Mapa1DTO> ExportarPdfAgrupado([FromBody] List<PeriodoDTO> socios,
            [FromQuery] string? datainicial = null, [FromQuery] string? datafinal = null)
        {

            try
            {
                var arquivo = _pdfService.gerarArquivoPdfBytesAgrupado(socios, datainicial, datafinal);

                if(arquivo.IsOk)
                {
                    byte[] ByteReport = arquivo.Data.ToArray();
                    return File(ByteReport, "application/pdf");
                }
                else
                {
                    return BadRequest(new { message = arquivo.Error });
                }
            }
            catch(Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }


        [HttpPost]
        [Route("ExportarExcelAgrupado")]
        [Authorize]
        public IActionResult ExportarExcelAgrupado([FromBody] List<PeriodoDTO> socios,
            [FromQuery] string? datainicial = null, [FromQuery] string? datafinal = null)
        {
            var arquivo = _pdfService.gerarArquivoExcelBytesAgrupado(socios, datainicial, datafinal);
            if (!arquivo.IsOk) return BadRequest(new { message = arquivo.Error });
            return File(arquivo.Data.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Relatorio_Mensal_Socios.xlsx");
        }

        //####################################################### IMAGEM #########################################################
        [HttpPost]
        [Route("ImprimirMapaInd")]
        [Authorize]
        public IActionResult ImprimirMapaInd([FromBody] ImagemRequest request)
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
                var arquivoReport = Path.Combine(".\\Report", "MapaGeralIndReport.frx");
                var arquivoPDF = $"MapaGeralIndReport{DateTime.Now:HHmmssfff}.pdf";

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
                return BadRequest(new {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar imagem: {ex.Message}"
                });
            }
        }




        //####################################################### LOOKUPS ########################################################
        [HttpGet]
        [Route("BuscarPeriodoMapas")]
        [Authorize]
        public ActionResult<Mapa1DTO> BuscarPeriodoMapas(string dtinicial, string dtfinal)
        {

            var Mapa = _CadMapaInd.BuscarPeriodoMapas(dtinicial, dtfinal);

            if (Mapa.IsOk)
            {
                return Ok(new { periodos = Mapa.Data });
            }
            else
            {
                return BadRequest(new { message = Mapa.Error });
            }
        }

        

        [HttpPost]
        [Route("BuscarSociosPeriodos")]
        [Authorize]
        public ActionResult<SocioComPeriodosDTO> BuscarSociosPeriodos([FromBody] BuscarSociosMapas request)
        {

            var Socios = _CadMapaInd.BuscarSociosPeriodos(request);

            if (Socios.IsOk)
            {
                return Ok(new { socios = Socios.Data });
            }
            else
            {
                //return BadRequest(new { message = Socios.Error });
                return BadRequest();
            }
        }





        //####################################################### Legados #########################################################
        [HttpGet]
        [Route("ExportarPdfDistIndLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> ExportarPdfDistIndLegado(int codigo, int codsocio)
        {
            try
            {
                var arquivo = _pdfService.gerarArquivoPdfBytesLegado(codigo, codsocio);
                if (arquivo.IsOk)
                {
                    byte[] ByteReport = arquivo.Data.ToArray();
                    var arquivoPDF = $"MapaIndReport{DateTime.Now:HHmmssfff}.pdf";
                    return File(ByteReport, "application/pdf", arquivoPDF, true);
                }
                else
                {
                    return BadRequest(new { message = arquivo.Error });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }


        [HttpPost]
        [Route("BuscarSociosPeriodosLegado")]
        [Authorize]
        public ActionResult<SocioComPeriodosDTO> BuscarSociosPeriodosLegado([FromBody] BuscarSociosMapas request)
        {

            var Socios = _CadMapaInd.BuscarSociosPeriodosLegado(request);

            if (Socios.IsOk)
            {
                return Ok(new { socios = Socios.Data });
            }
            else
            {
                //return BadRequest(new { message = Socios.Error });
                return BadRequest();
            }
        }

        [HttpGet]
        [Route("BuscarPeriodoMapasLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> BuscarPeriodoMapasLegado(string dtinicial, string dtfinal)
        {

            var Mapa = _CadMapaInd.BuscarPeriodoMapasLegado(dtinicial, dtfinal);

            if (Mapa.IsOk)
            {
                return Ok(new { periodos = Mapa.Data });
            }
            else
            {
                return BadRequest(new { message = Mapa.Error });
            }
        }

        [HttpPost]
        [Route("ExportarPdfAgrupadoLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> ExportarPdfAgrupadoLegado([FromBody] List<PeriodoDTO> socios)
        {

            try
            {
                var arquivo = _pdfService.gerarArquivoPdfBytesAgrupadoLegado(socios);

                if (arquivo.IsOk)
                {
                    byte[] ByteReport = arquivo.Data.ToArray();
                    return File(ByteReport, "application/pdf");
                }
                else
                {
                    return BadRequest(new { message = arquivo.Error });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        [HttpGet]
        [Route("EnviarEmailRelatorioLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> EnviarEmailRelatorioLegado(int codmapa, int codsocio, string periodo)
        {
            var Socios = _socios.GetAllSociosLegado();
            var pdfService = _pdfService.gerarArquivoPdfServidorLegado(codmapa, codsocio);

            if (Socios.IsOk && pdfService.IsOk)
            {

                string? pdf = pdfService.Data.FirstOrDefault();

                string[] atach = pdf != null ? new[] { pdf } : Array.Empty<string>();

                var to = Socios.Data.Find(x => x.CODSOCIO == codsocio).EMAIL;

                var body = $"Segue em anexo o relatório referente a {periodo}";

                var envio = _emailService.SendEmail("", to, $"Relatório de Distribuição {Socios.Data.Find(x => x.CODSOCIO == codsocio).NOME} {periodo}", body, atach);

                System.IO.File.Delete(pdf);

                if (envio.IsOk)
                {
                    return Ok(new { message = "Email enviado com sucesso!" });
                }
                else
                {
                    return BadRequest(new { message = envio.Error });
                }
            }
            else
            {
                return BadRequest(new { message = Socios.Error + "\n\n" + pdfService.Error });
            }
        }

        [HttpGet]
        [Route("getallMapaIndLegadoView")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetMapaIndLegado(int codigo, int codsocio)
        {
            //byte[] ByteReport;
            var Mapa1 = _CadMapaInd.GetMapaIndLegado(codigo, codsocio);

            var M = Mapa1.Data.FirstOrDefault().MAPA1;

            if (Mapa1.IsOk)
            {
                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                var Nucleos = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO)
                    .Select(g => new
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
                            if (!string.IsNullOrEmpty(t.CODIMPOSTO))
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
                    LinhaRelatDist.ORIGEM = t.ORIGEM.ToString();
                    LinhaRelatDist.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDist.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDist.VALOR = t.TOTAIS;
                    LinhaRelatDist.ADIANTAMENTO = t.ADIANTAMENTO;

                    foreach (var cc in TotaisdistSociosCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO && x.ORIGEM == t.ORIGEM);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDist.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = t.ORIGEM != "TOTAL" ? c.PORCENTF : "0,00";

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

                var Adiant = new List<AdiantamentosDTO>();

                if (RelatorioDist.FirstOrDefault().ADIANTAMENTO == 1)
                {
                    Adiant = Helper.DLookup<AdiantamentosDTO>($@"SELECT 
                            CODADIANTAMENTO,
                            CODSOCIO,
                            MOTIVO,
                            REPLACE(FORMAT(VALOR, 'N2', 'pt-BR'), 'R$', '') AS VALOR,
                            VALOR as VALORD,
                            CONVERT(varchar, DATA, 103) AS DATA,
                            CODUSUARIOCAD,
                            CONVERT(varchar, DTCRIACAO, 103) AS DTCRIACAO,
                            CODUSUARIOALT,
                            CONVERT(varchar, DTALTERACAO, 103) AS DTALTERACAO
                        FROM CADIANTAMENTOS
                        " +
                        $"where CODSOCIO = '{RelatorioDist.FirstOrDefault().CODSOCIO}' AND " +
                        $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                    if (Adiant.Count() > 0)
                    {
                        foreach (var v in RelatorioDist.Where(x => x.ORIGEM == "TOTAL"))
                        {
                            v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);
                            v.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR"));
                        }
                    }
                }

                return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, nucleos = Nucleos, nucleosheader = NucleosHeader });

            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }
    }
}
