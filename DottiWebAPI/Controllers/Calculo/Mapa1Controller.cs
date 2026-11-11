
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Charts;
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
using MySqlX.XDevAPI.Common;
using System.Collections.Generic;
using System.Globalization;
using System.Net.WebSockets;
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

        [HttpGet]
        [Route("GetReceitaAnual")]
        [Authorize]
        public IActionResult GetReceitaAnual(string data)
        {

            // Converte a string para DateTime
            DateTime dataInformada = DateTime.ParseExact(data, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            // Primeiro dia do ano
            DateTime primeiroDiaDoAno = new DateTime(dataInformada.Year, 1, 1);
            string primeiroDiaFormatado = primeiroDiaDoAno.ToString("dd/MM/yyyy");

            // Último dia do mês
            DateTime ultimoDiaDoMes = new DateTime(dataInformada.Year, dataInformada.Month, DateTime.DaysInMonth(dataInformada.Year, dataInformada.Month));
            string ultimoDiaFormatado = ultimoDiaDoMes.ToString("dd/MM/yyyy");

            try
            {
                var result = _CadMapa1.GetReceitaAnual(primeiroDiaFormatado, ultimoDiaFormatado);
                if (result.IsOk)
                {
                    return Ok(new { receitaAnual = result.Data.FirstOrDefault() });
                }
                else
                {
                    return BadRequest(new { message = result.Error });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Route("ImprimirMapa")]
        [Authorize]
        public IActionResult ImprimirMapa([FromBody] List<RelatorioMapa1> TabelaAba, string periodo, string Desc)
        {
            var Relatorio = new List<RelatorioMapaPdfDTO>();
            
            foreach (var item in TabelaAba)
            {
                var Linharelatorio = new RelatorioMapaPdfDTO();
                Linharelatorio.CGERENCIAL = item.CGERENCIAL == "" || item.CGERENCIAL == "0,00" ? "-" : item.CGERENCIAL;
                Linharelatorio.HISTORICO = item.HISTORICO == "" || item.HISTORICO == "0,00" ? "-" : item.HISTORICO;
                Linharelatorio.PARTICF = item.PARTICF == "" || item.PARTICF == "0,00" ? "-" : item.PARTICF;
                Linharelatorio.VALORFORMAT = item.VALORFORMAT == "" || item.VALORFORMAT == "0,00" ? "-" : item.VALORFORMAT;

                foreach(var i in item.CENTROSCUSTO)
                {
                    switch (i.NUCLEO)
                    {
                        case "CÍVEL":
                            Linharelatorio.CIVEL = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCIVEL = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "CRIME":
                            Linharelatorio.CRIME = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCRIME = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "FAMÍLIA":
                            Linharelatorio.FAMILIA = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PFAMILIA = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "ADMINISTRATIVO":
                            Linharelatorio.ADMIN = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PADMIN = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "REPASSE":
                            Linharelatorio.REPASSE = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PREPASSE = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        
                    }
                }

                Relatorio.Add(Linharelatorio);
            }

            try
            {

                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "CalculoReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ImprimirMapaTotalizado")]
        [Authorize]
        public IActionResult ImprimirMapaTotalizado([FromBody] List<RelatorioDistMapa1> TabelaAba, string periodo, string Desc)
        {
            var Relatorio = new List<RelatorioDistMapa1>();

            foreach (var item in TabelaAba)
            {
                var Linharelatorio = new RelatorioDistMapa1();
                Linharelatorio.SOCIO = item.SOCIO;
                Linharelatorio.VALORFORMAT = item.VALORFORMAT == "" || item.VALORFORMAT == "0,00" ? "-" : item.VALORFORMAT;
                Linharelatorio.VALORADIANT = item.VALORADIANT == "" || item.VALORADIANT == "0,00" ? "-" : "-" + item.VALORADIANT;
                Linharelatorio.TOTALCOMADIANT = item.TOTALCOMADIANT == "" || item.TOTALCOMADIANT == "0,00" ? "-" : item.TOTALCOMADIANT;
                Linharelatorio.RETENCAOIR = item.RETENCAOIR == "" || item.RETENCAOIR == "0,00" ? "-" : "-" + item.RETENCAOIR;
                Linharelatorio.VALORPAGAR = item.VALORPAGAR == "" || item.VALORPAGAR == "0,00" ? "-" : item.VALORPAGAR;

                Relatorio.Add(Linharelatorio);
            }

            try
            {

                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "TotalizadoReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstTotalizado", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ImprimirMapaDistGestao")]
        [Authorize]
        public IActionResult ImprimirMapaDistGestao([FromBody] List<RelatorioDistMapa1> TabelaAba, string periodo, string Desc)
        {
            try
            {
                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "DistGestaoReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(TabelaAba, "LstDistGestao", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ImprimirMapaDistFundoComum")]
        [Authorize]
        public IActionResult ImprimirMapaFundo([FromBody] List<RelatorioDistMapa1> TabelaAba, string periodo, string Desc)
        {
            var Relatorio = new List<RelatorioMapaPdfDTO>();

            foreach (var item in TabelaAba)
            {
                var Linharelatorio = new RelatorioMapaPdfDTO();
                Linharelatorio.CGERENCIAL = item.GRUPO;
                Linharelatorio.HISTORICO = item.SOCIO == "" || item.SOCIO == "0,00" ? "-" : item.SOCIO;
                Linharelatorio.PARTICF = item.PARTICF == "" || item.PARTICF == "0,00" ? "-" : item.PARTICF;
                Linharelatorio.VALORFORMAT = item.VALORFORMAT == "" || item.VALORFORMAT == "0,00" ? "-" : item.VALORFORMAT;

                foreach (var i in item.CENTROSCUSTO)
                {
                    switch (i.NUCLEO)
                    {
                        case "CÍVEL":
                            Linharelatorio.CIVEL = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCIVEL = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "CRIME":
                            Linharelatorio.CRIME = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCRIME = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "FAMÍLIA":
                            Linharelatorio.FAMILIA = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PFAMILIA = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "ADMINISTRATIVO":
                            Linharelatorio.ADMIN = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PADMIN = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "REPASSE":
                            Linharelatorio.REPASSE = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PREPASSE = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;

                    }
                }

                Relatorio.Add(Linharelatorio);
            }

            try
            {

                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "FundoComumReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ImprimirMapaDistNucleos")]
        [Authorize]
        public IActionResult ImprimirMapaNucleos([FromBody] List<RelatorioDistMapa1> TabelaAba, string periodo, string Desc)
        {
            var Relatorio = new List<RelatorioMapaPdfDTO>();

            foreach (var item in TabelaAba)
            {
                var Linharelatorio = new RelatorioMapaPdfDTO();
                Linharelatorio.CGERENCIAL = item.GRUPO;
                Linharelatorio.HISTORICO = item.SOCIO == "" || item.SOCIO == "0,00" ? "-" : item.SOCIO;
                Linharelatorio.PARTICF = item.PARTICF == "" || item.PARTICF == "0,00" ? "-" : item.PARTICF;
                Linharelatorio.VALORFORMAT = item.VALORFORMAT == "" || item.VALORFORMAT == "0,00" ? "-" : item.VALORFORMAT;

                foreach (var i in item.CENTROSCUSTO)
                {
                    switch (i.NUCLEO)
                    {
                        case "CÍVEL":
                            Linharelatorio.CIVEL = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCIVEL = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "CRIME":
                            Linharelatorio.CRIME = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PCRIME = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "FAMÍLIA":
                            Linharelatorio.FAMILIA = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PFAMILIA = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "ADMINISTRATIVO":
                            Linharelatorio.ADMIN = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PADMIN = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;
                        case "REPASSE":
                            Linharelatorio.REPASSE = i.VALORFORMAT == "" || i.VALORFORMAT == "0,00" ? "-" : i.VALORFORMAT;
                            Linharelatorio.PREPASSE = i.PORCENTF == "" || i.PORCENTF == "0,00" ? "-" : i.PORCENTF;
                            break;

                    }
                }

                Relatorio.Add(Linharelatorio);
            }

            try
            {

                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "NucleosReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ImprimirMapaReceitaAnual")]
        [Authorize]
        public IActionResult ImprimirMapaReceitaAnual([FromBody] RelatorioMapa1AnualDTO TabelaAba, string periodo, string Desc)
        {
            var Relatorio = new List<RelatorioMapaPdfDTO>();
            var Linharelatorio = new RelatorioMapaPdfDTO();

            foreach (var item in TabelaAba.Relatorio)
            {
                Linharelatorio = new RelatorioMapaPdfDTO();
                Linharelatorio.DATA = Convert.ToDateTime(item.DtInicial).ToString("MM/yyyy");

                foreach (var i in item.CentrosCusto)
                {
                    switch (i.Nucleo)
                    {
                        case "CÍVEL":
                            Linharelatorio.CIVEL = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            Linharelatorio.PCIVEL = i.Porcentf == "" || i.Porcentf == "0,00" ? "-" : i.Porcentf;
                            break;
                        case "CRIME":
                            Linharelatorio.CRIME = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            Linharelatorio.PCRIME = i.Porcentf == "" || i.Porcentf == "0,00" ? "-" : i.Porcentf;
                            break;
                        case "FAMÍLIA":
                            Linharelatorio.FAMILIA = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            Linharelatorio.PFAMILIA = i.Porcentf == "" || i.Porcentf == "0,00" ? "-" : i.Porcentf;
                            break;
                        case "ADMINISTRATIVO":
                            Linharelatorio.ADMIN = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            Linharelatorio.PADMIN = i.Porcentf == "" || i.Porcentf == "0,00" ? "-" : i.Porcentf;
                            break;
                        case "REPASSE":
                            Linharelatorio.REPASSE = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            Linharelatorio.PREPASSE = i.Porcentf == "" || i.Porcentf == "0,00" ? "-" : i.Porcentf;
                            break;
                        case "Total Geral":
                            Linharelatorio.ACUMULADO = i.ValorFormat == "" || i.ValorFormat == "0,00" ? "-" : i.ValorFormat;
                            break;

                    }
                }

                Relatorio.Add(Linharelatorio);
            }

            Linharelatorio = new RelatorioMapaPdfDTO();
            foreach (var item in TabelaAba.TotalCentosCusto)
            {
                
                Linharelatorio.DATA = "TOTAL";

                switch (item.Nucleo)
                {
                    case "CÍVEL":
                        Linharelatorio.CIVEL = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;
                    case "CRIME":
                        Linharelatorio.CRIME = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;
                    case "FAMÍLIA":
                        Linharelatorio.FAMILIA = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;
                    case "ADMINISTRATIVO":
                        Linharelatorio.ADMIN = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;
                    case "REPASSE":
                        Linharelatorio.REPASSE = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;
                    case "Total Geral":
                        Linharelatorio.ACUMULADO = item.ValorFormat == "" || item.ValorFormat == "0,00" ? "-" : item.ValorFormat;
                        break;

                }
            }

            Relatorio.Add(Linharelatorio);

            try
            {

                byte[] ByteReport;
                var webreport = new WebReport();

                var arquivoReport = Path.Combine(".\\Report", "ReceitaAnualReport.frx");
                var arquivoPDF = $"GeralReport_{DateTime.Now:HHmmssfff}.pdf";

                webreport.Report.Load(arquivoReport);

                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstAnual", 10, true);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.SetParameterValue("Descricao", Desc);

                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                var filePath = Path.Combine(".\\Report", arquivoPDF);

                return File(ByteReport, "application/pdf", arquivoPDF, true);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = 400,
                    statusText = "Bad Request",
                    message = $"Erro ao processar PDF: {ex.Message}"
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
                    wsReceitaTotal.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsReceitaTotal.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsReceitaTotal.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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
                    wsBloqueio.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsBloqueio.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsBloqueio.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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
                    wsReceitasLiberadas.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsReceitasLiberadas.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsReceitasLiberadas.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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
                    wsRepasse.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsRepasse.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsRepasse.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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
                    worksheetPagar.Cell(rowPagar, 8).Value = Helper.FormatarValor(item.VBRUTO);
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

                    System.IO.File.Delete(filePath);

                    return File(fileBytes, "application/vnd.ms-excel", fileName);


                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Erro ao processar o arquivo: {ex.Message}");
                }
            }

        }

        [HttpGet]
        [Route("GetDetalhesMapa1ExcelLegado")]
        [Authorize]
        public IActionResult GetDetalhesMapa1ExcelLegado(string datainicial, string datafinal)
        {
            if (string.IsNullOrWhiteSpace(datainicial) || string.IsNullOrWhiteSpace(datafinal))
            {
                return BadRequest(new { message = "Datas inválidas." });
            }

            var contasReceber = Helper.DLookupLegado<CReceberDTO>("HCRECEBER",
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
                    wsReceitaTotal.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsReceitaTotal.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsReceitaTotal.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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


                var lstReceitaBloqueada = Helper.DLookupLegado<CReceberDTO>("HCRECEBER",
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
                    wsBloqueio.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsBloqueio.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsBloqueio.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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


                var lstReceitaLiberada = Helper.DLookupLegado<CReceberDTO>("HCRECEBER",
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
                    wsReceitasLiberadas.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsReceitasLiberadas.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsReceitasLiberadas.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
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
                    wsRepasse.Cell(rowReceber, 9).Value = Helper.FormatarValor(item.VBRUTO);
                    wsRepasse.Cell(rowReceber, 10).Value = Helper.FormatarValor(item.VALOR);
                    wsRepasse.Cell(rowReceber, 11).Value = Helper.FormatarValor(item.VALORCC);
                    wsRepasse.Cell(rowReceber, 12).Value = item.DESCRICAOCC;
                    wsRepasse.Cell(rowReceber, 13).Value = item.PORCCENTROCUSTO;
                    wsRepasse.Cell(rowReceber, 14).Value = item.COMPLEMENTO;
                    wsRepasse.Cell(rowReceber, 15).Value = item.FPAGAMENTO;
                    wsRepasse.Cell(rowReceber, 16).Value = Formatte(item.DTCRIACAO);
                    wsRepasse.Cell(rowReceber, 17).Value = item.CODUSUARIOCAD;

                    rowReceber++;
                }

                var lstContasPagar = Helper.DLookupLegado<CPagarDTO>("HCPAGAR",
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
                    worksheetPagar.Cell(rowPagar, 8).Value = Helper.FormatarValor(item.VBRUTO);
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

                    System.IO.File.Delete(filePath);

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

                var TotaisDistFundoComum = Mapa1.Data.FirstOrDefault()?.DISTRIB.Where(x => x.CODGRUPO != 9).OrderBy(x => x.CODSOCIO).ToList();
                var TotaisDistFundoComumCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.Where(x => x.CODNUCLEO != 13).GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisDistGestao = Mapa1.Data.FirstOrDefault()?.DISTRIB.Where(x => x.CODGRUPO == 9).ToList();

                var TotaisDistNucleos = Mapa1.Data.FirstOrDefault()?.DISTRIB2.OrderBy(x => x.CODSOCIO).ToList();
                var TotaisDistNucleosCC = Mapa1.Data.FirstOrDefault()?.DISTRIB2CC.Where(x => x.CODNUCLEO != 13).GroupBy(x => x.CODNUCLEO).ToList();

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

                                    var aux = LinhaRelat.CENTROSCUSTO.Exists(y => y.CGERENCIAL == LinhaRelat.CGERENCIAL && y.NUCLEO == c.NUCLEO);
                                    if (aux)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        var aux2 = Relatorio.Exists(x => x.CGERENCIAL == c.CGERENCIAL && x.VALORFORMAT == c.VALORFORMAT);
                                        if(aux2)
                                            continue;
                                    }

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



                var RelatorioDistFundoComum = new List<RelatorioDistMapa1>();
                var LinhaRelatDistFundoComum = new RelatorioDistMapa1();

                foreach (var t in TotaisDistFundoComum.OrderBy(x => x.NOME))
                {
                    LinhaRelatDistFundoComum.CODIGO = t.CODIGO.ToString();
                    LinhaRelatDistFundoComum.CODSOCIO = t.CODSOCIO.ToString();
                    LinhaRelatDistFundoComum.GRUPO = t.GRUPO.ToString();
                    LinhaRelatDistFundoComum.CODGRUPO = t.CODGRUPO.ToString();
                    LinhaRelatDistFundoComum.SOCIO = t.NOME.ToString();
                    LinhaRelatDistFundoComum.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDistFundoComum.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDistFundoComum.VALOR = Decimal.Round(t.TOTAIS,2);
                    LinhaRelatDistFundoComum.ADIANTAMENTO = t.ADIANTAMENTO;

                    foreach (var cc in TotaisDistFundoComumCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDistFundoComum.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = c.PORCENTF;

                                LinhaRelatDistFundoComum.CENTROSCUSTO.Add(LinhaCC);

                                LinhaCC = new RelatorioDistCentrosCustoDTO();
                            }
                        }
                        else
                        {
                            LinhaRelatDistFundoComum.CENTROSCUSTO.Add(LinhaCC);
                        }
                    }

                    RelatorioDistFundoComum.Add(LinhaRelatDistFundoComum);
                    LinhaRelatDistFundoComum = new RelatorioDistMapa1();

                }






                var RelatorioDistGest = new List<RelatorioDistMapa1>();
                var LinhaRelatDistGest = new RelatorioDistMapa1();


                var novodist1 = new RelatorioDistMapa1
                {
                    CODIGO = "0",//(TotaisDistGestao.Count + 1),
                    CODSOCIO = "0",
                    GRUPO = "TOTAIS",
                    CODGRUPO = "0",
                    SOCIO = "-",
                    PARTICF = TotaisDistGestao.Sum(x => x.PORCENTAGEM).ToString("N2", new CultureInfo("pt-BR")),
                    VALORFORMAT = TotaisDistGestao.Sum(x => x.TOTAIS).ToString("N2", new CultureInfo("pt-BR")),
                    VALOR = Decimal.Round(TotaisDistGestao.Sum(x => x.TOTAIS), 2)
                };
                RelatorioDistGest.Add(novodist1);

                foreach (var t in TotaisDistGestao.OrderByDescending(x => x.PORCENTAGEM))
                {
                    LinhaRelatDistGest.CODIGO = t.CODIGO.ToString();
                    LinhaRelatDistGest.CODSOCIO = t.CODSOCIO.ToString();
                    LinhaRelatDistGest.GRUPO = t.GRUPO.ToString();
                    LinhaRelatDistGest.CODGRUPO = t.CODGRUPO.ToString();
                    LinhaRelatDistGest.SOCIO = t.NOME.ToString();
                    LinhaRelatDistGest.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDistGest.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDistGest.VALOR = Decimal.Round(t.TOTAIS, 2);
                    LinhaRelatDistGest.ADIANTAMENTO = t.ADIANTAMENTO;
                    /*foreach (var cc in TotaisdistSociosCC)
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
                    }*/

                    RelatorioDistGest.Add(LinhaRelatDistGest);

                    LinhaRelatDistGest = new RelatorioDistMapa1();

                }
                



                var RelatorioDistNucleos = new List<RelatorioDistMapa1>();
                var LinhaRelatDistNucleos = new RelatorioDistMapa1();

                foreach (var t in TotaisDistNucleos.OrderBy(x => x.NOME))
                {

                    //if(t.NOME == "PEDRO GALLOTTI")
                    //{
                    //    continue;
                    //}

                    LinhaRelatDistNucleos.CODIGO = t.CODIGO.ToString();
                    LinhaRelatDistNucleos.CODSOCIO = t.CODSOCIO.ToString();
                    LinhaRelatDistNucleos.GRUPO = t.GRUPO.ToString();
                    LinhaRelatDistNucleos.CODGRUPO = t.CODGRUPO.ToString();
                    LinhaRelatDistNucleos.SOCIO = t.NOME.ToString();
                    LinhaRelatDistNucleos.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDistNucleos.VALOR = Decimal.Round(t.TOTAIS, 2);
                    LinhaRelatDistNucleos.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDistNucleos.ADIANTAMENTO = t.ADIANTAMENTO;

                    foreach (var cc in TotaisDistNucleosCC)
                    {
                        var LinhaCC = new RelatorioDistCentrosCustoDTO();
                        var socio = cc.Where(x => x.CODSOCIO == t.CODSOCIO);
                        if (socio.Any())
                        {
                            foreach (var c in socio)
                            {
                                LinhaCC.CODIGO += c.CODIGO;
                                LinhaCC.CODSOCIO = LinhaRelatDistNucleos.CODSOCIO;
                                LinhaCC.NUCLEO = c.NUCLEO;
                                LinhaCC.VALORFORMAT = c.VALORFORMAT;
                                LinhaCC.PORCENTF = c.PORCENTF;

                                LinhaRelatDistNucleos.CENTROSCUSTO.Add(LinhaCC);

                                LinhaCC = new RelatorioDistCentrosCustoDTO();
                            }
                        }
                        else
                        {
                            LinhaRelatDistNucleos.CENTROSCUSTO.Add(LinhaCC);
                        }
                    }

                    RelatorioDistNucleos.Add(LinhaRelatDistNucleos);
                    LinhaRelatDistNucleos = new RelatorioDistMapa1();

                }




                // Calculo aba Totalizado

                //guarda o item total dos grupos fundo e nucleos
                var tot = RelatorioDistFundoComum.Where(x => x.CODGRUPO == "0");

                var RelatorioDistFundoComumOrdenado = new List<RelatorioDistMapa1>();
                RelatorioDistFundoComumOrdenado.AddRange(RelatorioDistFundoComum);
                RelatorioDistFundoComumOrdenado.Remove(tot.FirstOrDefault());
                RelatorioDistFundoComumOrdenado.AddRange(RelatorioDistGest.Where(x => x.CODGRUPO != "0").OrderBy(x => x.SOCIO));
                var ordenado = new List<RelatorioDistMapa1>();
                ordenado = RelatorioDistFundoComumOrdenado.OrderBy(x => x.SOCIO).ToList();
                RelatorioDistFundoComumOrdenado.Clear();
                RelatorioDistFundoComumOrdenado.Add(tot.FirstOrDefault());
                RelatorioDistFundoComumOrdenado.AddRange(ordenado);

                decimal totalValorAdiantCol = 0;
                decimal totalIRCol = 0;
                var totalGestao = Decimal.Round(TotaisDistGestao.Sum(x => x.TOTAIS), 2);

                var relatorioFiltrado = RelatorioDistFundoComumOrdenado
                    .Concat(RelatorioDistNucleos)
                    .GroupBy(x => x.CODSOCIO)
                    .Select(g =>
                    {
                        decimal totalValorAdiant = 0;
                        decimal valorIR = 0;
                        decimal percentIR = 0;

                        var valorTotal = g.Sum(x => x.VALOR);

                        if (g.Key != "0")
                        {
                            percentIR = HistoricoRetencaoIR.BuscarPercentual(valorTotal, Mapa1.Data?.FirstOrDefault()?.MAPA1);
                            if (percentIR > 0)
                            {
                                valorIR = (valorTotal * (percentIR / 100));
                                totalIRCol += valorIR;
                            }

                            if (g.First()?.ADIANTAMENTO == 1)
                            {
                                totalValorAdiant = Helper.BuscarAdiantamentos(g.Key, Mapa1.Data?.FirstOrDefault()?.MAPA1.DTINICIAL, Mapa1.Data?.FirstOrDefault()?.MAPA1.DTFINAL);
                                totalValorAdiantCol += totalValorAdiant;
                            }
                        }

                        return new RelatorioDistMapa1
                        {
                            CODSOCIO = g.Key,
                            GRUPO = g.First()?.GRUPO,
                            CODGRUPO = g.First()?.CODGRUPO,
                            ADIANTAMENTO = g.First()?.ADIANTAMENTO,
                            SOCIO = g.First()?.CODGRUPO == "0" ? "TOTAIS" : g.FirstOrDefault()?.SOCIO,
                            VALOR = valorTotal,
                            VALORFORMAT = valorTotal.ToString("N2", new CultureInfo("pt-BR")),
                            RETENCAOIR = valorIR.ToString("N2", new CultureInfo("pt-BR")),
                            VALORADIANT = totalValorAdiant.ToString("N2", new CultureInfo("pt-BR")),
                            TOTALCOMADIANT = (valorTotal - totalValorAdiant).ToString("N2", new CultureInfo("pt-BR")),
                            VALORPAGAR = (valorTotal - totalValorAdiant - valorIR).ToString("N2", new CultureInfo("pt-BR")),
                        };
                    }).ToList();

               
                foreach (var item in relatorioFiltrado.Where(x => x.CODGRUPO == "0"))
                {
                    item.VALOR += totalGestao;
                    item.VALORFORMAT = item.VALOR.ToString("N2", new CultureInfo("pt-BR"));
                    item.RETENCAOIR = totalIRCol.ToString("N2", new CultureInfo("pt-BR"));
                    item.VALORADIANT = totalValorAdiantCol.ToString("N2", new CultureInfo("pt-BR"));
                    item.TOTALCOMADIANT = (item.VALOR - totalValorAdiantCol).ToString("N2", new CultureInfo("pt-BR"));
                    item.VALORPAGAR = (item.VALOR - totalValorAdiantCol - totalIRCol).ToString("N2", new CultureInfo("pt-BR"));
                }


                //  Ordenar com TOTAIS por primeiro
                var RelatorioDistTot = relatorioFiltrado
                    //.OrderBy(x => x.CODGRUPO == "0" ? 1 : 0) // TOTAIS (grupo 0) por último
                    //.ThenBy(x => x.SOCIO)
                    .ToList();


                return Ok(new { mapa1 = Relatorio , distrib = RelatorioDistFundoComum, 
                    distrib2 = RelatorioDistNucleos, distrib3 = RelatorioDistGest, 
                    distribTot = RelatorioDistTot, nucleos = Nucleos, 
                    nucleosheader = NucleosHeader });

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




        [HttpPost]
        [Route("cadMapa1Legado")]
        [Authorize]
        public ActionResult<Mapa1DTO> CadastrarMapa1LegadoAsync([FromBody] Mapa1DTO Mapa1)
        {
            if (Mapa1 == null)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o evento a ser cadastrado." });
            }

            var retorno = _CadMapa1.CadastrarMapa1Legado(Mapa1);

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
        [Route("getallMapa1Legado")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1LegadoAsync(string datainicial, string datafinal)
        {

            var Mapa1 = _CadMapa1.GetAllMapa1Legado(datainicial, datafinal);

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
        [Route("getallMapa1viewLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1LegadoAsync(int codigo)
        {
            //byte[] ByteReport;
            var Mapa1 = _CadMapa1.GetAllMapa1Legado(codigo);

            if (Mapa1.IsOk)
            {
                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                var Totaisdist2Socios = Mapa1.Data.FirstOrDefault()?.DISTRIB2.ToList();
                var Totaisdist2SociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIB2CC.GroupBy(x => x.CODNUCLEO).ToList();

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

                                    var aux = LinhaRelat.CENTROSCUSTO.Exists(y => y.CGERENCIAL == LinhaRelat.CGERENCIAL && y.NUCLEO == c.NUCLEO);
                                    if (aux)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        var aux2 = Relatorio.Exists(x => x.CGERENCIAL == c.CGERENCIAL && x.VALORFORMAT == c.VALORFORMAT);
                                        if (aux2)
                                            continue;
                                    }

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
                    LinhaRelatDist.CODGRUPO = t.CODGRUPO.ToString();
                    LinhaRelatDist.SOCIO = t.NOME.ToString();
                    LinhaRelatDist.PARTICF = string.IsNullOrEmpty(t.PORCENTF) || t.PORCENTF == "0,00" ? "" : t.PORCENTF;
                    LinhaRelatDist.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDist.VALOR = Decimal.Round(t.TOTAIS, 2);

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
                    LinhaRelatDist2.CODGRUPO = t.CODGRUPO.ToString();
                    LinhaRelatDist2.SOCIO = t.NOME.ToString();
                    LinhaRelatDist2.VALORFORMAT = t.VALORFORMAT;
                    LinhaRelatDist2.VALOR = Decimal.Round(t.TOTAIS, 2);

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

                var relatorioFiltrado = RelatorioDist
                    .Where(x => x.CODGRUPO != "7" && x.CODGRUPO != "8")
                    .Concat(RelatorioDist2.Where(x => x.CODGRUPO != "7" && x.CODGRUPO != "8"))
                    .GroupBy(x => x.CODSOCIO)
                    .Select(g =>
                    {
                        var valorTotal = g.Sum(x => x.VALOR);
                        return new RelatorioDistMapa1
                        {
                            CODSOCIO = g.Key,
                            GRUPO = g.First()?.GRUPO,
                            CODGRUPO = g.First()?.CODGRUPO,
                            SOCIO = g.FirstOrDefault()?.SOCIO,
                            VALOR = valorTotal,
                            VALORFORMAT = valorTotal.ToString("N2", new CultureInfo("pt-BR"))
                        };
                    })
                    .ToList();

                // Calcular o total dos grupos 7 e 8
                var totalGrupos78 = RelatorioDist
                    .Concat(RelatorioDist2)
                    .Where(x => x.CODGRUPO == "7" || x.CODGRUPO == "8")
                    .Sum(x => x.VALOR);

                // Localizar o item do grupo "0" (TOTAIS) e subtrair
                var totais = relatorioFiltrado.FirstOrDefault(x => x.CODGRUPO == "0");
                if (totais != null)
                {
                    totais.VALOR -= totalGrupos78;
                    totais.VALORFORMAT = totais.VALOR.ToString("N2", new CultureInfo("pt-BR"));
                }

                //  Ordenar com TOTAIS por último
                var RelatorioDistTot = relatorioFiltrado
                    .OrderBy(x => x.CODGRUPO == "0" ? 1 : 0) // TOTAIS (grupo 0) por último
                    .ThenBy(x => x.SOCIO)
                    .ToList();


                return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, distrib2 = RelatorioDist2, distribTot = RelatorioDistTot, nucleos = Nucleos, nucleosheader = NucleosHeader });

            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        [HttpGet]
        [Route("GetReceitaAnualLegado")]
        [Authorize]
        public IActionResult GetReceitaAnualLegado(string data)
        {

            // Converte a string para DateTime
            DateTime dataInformada = DateTime.ParseExact(data, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            // Primeiro dia do ano
            DateTime primeiroDiaDoAno = new DateTime(dataInformada.Year, 1, 1);
            string primeiroDiaFormatado = primeiroDiaDoAno.ToString("dd/MM/yyyy");

            // Último dia do mês
            DateTime ultimoDiaDoMes = new DateTime(dataInformada.Year, dataInformada.Month, DateTime.DaysInMonth(dataInformada.Year, dataInformada.Month));
            string ultimoDiaFormatado = ultimoDiaDoMes.ToString("dd/MM/yyyy");

            try
            {
                var result = _CadMapa1.GetReceitaAnualLegado(primeiroDiaFormatado, ultimoDiaFormatado);
                if (result.IsOk)
                {
                    return Ok(new { receitaAnual = result.Data.FirstOrDefault() });
                }
                else
                {
                    return BadRequest(new { message = result.Error });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("FecharMapaLegado")]
        [Authorize]
        public ActionResult<Mapa1DTO> FecharMapaLegado(int codigo, bool fechado, string dtinicial, string dtfinal, string codusuario)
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
                Mapa1 = _CadMapa1.ReabrirMapaLegado(mapa);
            }
            else
            {
                Mapa1 = _CadMapa1.FecharMapaLegado(mapa);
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

        [HttpDelete]
        [Route("deleteMapa1Legado")]
        [Authorize]
        public ActionResult DeleteMapa1LegadoAsync(int codigo)
        {
            if (codigo == 0)
            {
                return BadRequest(new { message = "O servidor não conseguiu receber o usuario a ser excluido." });
            }

            var retorno = _CadMapa1.DeletarMapa1Legado(codigo);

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
