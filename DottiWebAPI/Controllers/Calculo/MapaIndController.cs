
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Service;
using FastReport.Web;
using FastReport.Export.PdfSimple;
using FastReport.Export.Image;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using ClosedXML.Excel;
using DottiWebAPI.Services;
using System.Globalization;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class MapaIndController : ControllerBase
    {
        private readonly MapaIndInterface _CadMapaInd;
        public MapaIndController(MapaIndInterface CadMapa1Interface)
        {
            _CadMapaInd = CadMapa1Interface;
        }

        [HttpGet]
        [Route("getallMapaIndView")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetMapaInd(int codigo,int codsocio)
        {
            //byte[] ByteReport;
            var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);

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

               

                return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, nucleos = Nucleos, nucleosheader = NucleosHeader });

            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        [HttpGet]
        [Route("ExportarPdfDistInd")]
        [Authorize]
        public ActionResult<Mapa1DTO> ExportarPdfDistInd(int codigo, int codsocio,string htmlcalc)
        {
            //byte[] ByteReport;
            var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);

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

                foreach (var t in TotaisSeparadosCgerencial.Where(x => x.CODIGO != "1"))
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

                var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";

                foreach(var item in RelatorioDist)
                {
                    item.CENTROSCUSTO = item.CENTROSCUSTO.Where(x => x.CODSOCIO != "").ToList();
                }

                byte[] ByteReport;
                var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                var arquivoPDF = $"MapaIndReport-{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}.pdf";
                webreport.Report.Load(arquivoReport);
                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                webreport.Report.Dictionary.RegisterBusinessObject(RelatorioDist, "LstRelatorioDist", 10, true);
                webreport.Report.Dictionary.RegisterBusinessObject(Nucleos, "LstNucleos", 10, true);
                webreport.Report.SetParameterValue("Socio", RelatorioDist.FirstOrDefault().SOCIO);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.Dictionary.RegisterBusinessObject(htmlcalc, "HtmlCalc", 10, true);
                //webreport.Report.SetParameterValue("HtmlCalc", htmlcalc); 
                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();

                return File(ByteReport, "application/pdf", arquivoPDF, true);

                //return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, nucleos = Nucleos, nucleosheader = NucleosHeader });

            }
            else
            {
                return BadRequest(new { message = Mapa1.Error });
            }
        }

        //public ActionResult GerarPDF(RelatorioMapa1 Relatorio, RelatorioDistMapa1 RelatorioDist,VariableDe)
        //{
        //    return Ok(new { mapa1 = Relatorio, distrib = RelatorioDist, nucleos = Nucleos, nucleosheader = NucleosHeader });
        //}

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


    }
}
