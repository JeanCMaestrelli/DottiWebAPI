
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Presentation;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces;
using DottiWebAPI.Interfaces.Calculo;
using DottiWebAPI.Service;
using DottiWebAPI.Services;
using FastReport;
using FastReport.Export.Image;
using FastReport.Export.PdfSimple;
using FastReport.Table;
using FastReport.Web;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.VisualBasic.Syntax;
using Microsoft.Win32;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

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
        public ActionResult<Mapa1DTO> ExportarPdfDistInd(int codigo, int codsocio)
        {
            var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);

            if (Mapa1.IsOk)
            {
                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

               
                var Relatorio = RelatorioGeral1(TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                var Relatorio1Dist = RelatorioDist1(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                

                var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";


                byte[] ByteReport;
                var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                var arquivoPDF = $"MapaIndReport-{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}.pdf";
                webreport.Report.Load(arquivoReport);
                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist, "LstRelatorioDist", 10, true);
                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio2Dist, "LstRelatorio2Dist", 10, true);
                webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist.FirstOrDefault().CENTROSCUSTO, "LstCentrosCusto", 10, true);
                //webreport.Report.Dictionary.RegisterBusinessObject(Nucleos, "LstNucleos", 10, true);
                webreport.Report.SetParameterValue("Socio", Relatorio1Dist.FirstOrDefault().SOCIO);
                webreport.Report.SetParameterValue("Periodo", periodo);
                //webreport.Report.Dictionary.RegisterBusinessObject(htmlcalc, "HtmlCalc", 10, true);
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
        
        private List<RelatorioMapa1> RelatorioGeral1(List<Mapa1TotaisDTO> TotaisSeparadosCgerencial, List<IGrouping<string?, Mapa1CentroCustoDTO>> CCustoSeparadosNucleo)
        {
            //################ CALCULO MAPA #####################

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

            return Relatorio;

            //################ CALCULO MAPA #####################
        }

        private List<RelatorioDistMapa1> RelatorioDist1(List<Mapa1DistDTO> TotaisdistSocios, 
            List<IGrouping<int, Mapa1DistCCDTO>> TotaisdistSociosCC,
            List<Mapa1TotaisDTO> TotaisSeparadosCgerencial,
            List<IGrouping<string?, Mapa1CentroCustoDTO>> CCustoSeparadosNucleo)
        {
            //################ RELATÓRIO DISTRIBUIÇÃO SOCIOS #####################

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

                if (LinhaRelatDist.ORIGEM == "MAPA1")
                {
                    LinhaRelatDist.TOTALMAPA = TotaisSeparadosCgerencial.Where(x => x.CGERENCIAL == "7").FirstOrDefault().VALORFORMAT;
                    LinhaRelatDist.DESCMAPA = "-    FUNDO 33%   -";
                }
                else if (LinhaRelatDist.ORIGEM == "MAPA2")
                {
                    LinhaRelatDist.TOTALMAPA = TotaisSeparadosCgerencial.Where(x => x.CGERENCIAL == "9").FirstOrDefault().VALORFORMAT;
                    LinhaRelatDist.DESCMAPA = "-    RESULTADO LÍQUIDO   -";
                }
                else 
                {
                    LinhaRelatDist.TOTALMAPA = "-";
                }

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

                                var nucleos = CCustoSeparadosNucleo.FirstOrDefault(g => g.Key == c.CODNUCLEO.ToString());

                                if (LinhaRelatDist.ORIGEM == "MAPA1")
                                {
                                    LinhaCC.TOTALNUCLEO = nucleos.Where(x => x.CGERENCIAL == "7").FirstOrDefault().VALORFORMAT;
                                }
                                else if (LinhaRelatDist.ORIGEM == "MAPA2")
                                {
                                    LinhaCC.TOTALNUCLEO = nucleos.Where(x => x.CGERENCIAL == "9").FirstOrDefault().VALORFORMAT;
                                }
                                else
                                {
                                    LinhaCC.TOTALNUCLEO = "-";
                                    LinhaCC.PORCENTF = "-";
                                }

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

            foreach (var item in RelatorioDist)
            {
                item.CENTROSCUSTO = item.CENTROSCUSTO.Where(x => x.CODSOCIO != "").ToList();
            }

            //################ RELATÓRIO DISTRIBUIÇÃO SOCIOS #####################

            return RelatorioDist;

        }

        private List<RelatorioDistMapa1> RelatorioDist2(List<Mapa1DistDTO> TotaisdistSocios,
            List<IGrouping<int, Mapa1DistCCDTO>> TotaisdistSociosCC,
            List<Mapa1TotaisDTO> TotaisSeparadosCgerencial,
            List<IGrouping<string?, Mapa1CentroCustoDTO>> CCustoSeparadosNucleo)
        {
            //################ RELATÓRIO DISTRIBUIÇÃO SOCIOS #####################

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

                if (LinhaRelatDist.ORIGEM == "MAPA1")
                {
                    LinhaRelatDist.TOTALMAPA = TotaisSeparadosCgerencial.Where(x => x.CGERENCIAL == "7").FirstOrDefault().VALORFORMAT;
                    LinhaRelatDist.DESCMAPA = " -  FUNDO 33%";
                }
                else if (LinhaRelatDist.ORIGEM == "MAPA2")
                {
                    LinhaRelatDist.TOTALMAPA = TotaisSeparadosCgerencial.Where(x => x.CGERENCIAL == "9").FirstOrDefault().VALORFORMAT;
                    LinhaRelatDist.DESCMAPA = " -  RESULTADO LÍQUIDO";
                }
                else 
                {
                    LinhaRelatDist.DESCMAPA = "MAPA1 E MAPA2";
                }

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

                                var nuc = CCustoSeparadosNucleo.FirstOrDefault(g => g.Key == c.CODNUCLEO.ToString());

                                if (LinhaRelatDist.ORIGEM == "MAPA1")
                                {
                                    LinhaCC.TOTALNUCLEO = nuc.Where(x => x.CGERENCIAL == "7").FirstOrDefault().VALORFORMAT;
                                }
                                else if (LinhaRelatDist.ORIGEM == "MAPA2")
                                {
                                    LinhaCC.TOTALNUCLEO = nuc.Where(x => x.CGERENCIAL == "9").FirstOrDefault().VALORFORMAT;
                                }
                                else
                                {
                                    LinhaCC.TOTALNUCLEO = "-";
                                    LinhaCC.PORCENTF = "-";
                                }

                                LinhaRelatDist.CENTROSCUSTO.Add(LinhaCC);

                                LinhaCC = new RelatorioDistCentrosCustoDTO();

                            }
                        }
                        else
                        {
                            var nucleos = CCustoSeparadosNucleo.FirstOrDefault(g => g.Key == cc.FirstOrDefault().CODNUCLEO.ToString());
                            LinhaCC.CODIGO += t.CODIGO;
                            LinhaCC.CODSOCIO = LinhaRelatDist.CODSOCIO;
                            LinhaCC.NUCLEO = cc.FirstOrDefault().NUCLEO;
                            LinhaCC.VALORFORMAT = "-";
                            LinhaCC.TOTALNUCLEO = nucleos.Where(x => x.CGERENCIAL == "9").FirstOrDefault().VALORFORMAT;
                            LinhaCC.PORCENTF = "-";
                            LinhaRelatDist.CENTROSCUSTO.Add(LinhaCC);

                        }
                    }

                RelatorioDist.Add(LinhaRelatDist);

                LinhaRelatDist = new RelatorioDistMapa1();

            }

            foreach (var item in RelatorioDist)
            {
                var LinhaCC = new RelatorioDistCentrosCustoDTO();
                item.CENTROSCUSTO = item.CENTROSCUSTO.Where(x => x.CODSOCIO != "").Select(x =>
                {
                    x.NUCLEO = Regex.Replace(x.NUCLEO, "(?i)ADMINISTRATIVO", "ADMIN");
                    return x;
                })
                .ToList();

                
                LinhaCC.CODSOCIO = item.CODSOCIO;
                LinhaCC.NUCLEO = "TOTAL";
                LinhaCC.VALORFORMAT = item.VALORFORMAT;
                LinhaCC.TOTALNUCLEO = item.TOTALMAPA == null ? "-": item.TOTALMAPA;
                LinhaCC.PORCENTF = "-";

                item.CENTROSCUSTO.Add(LinhaCC);
            }

            //################ RELATÓRIO DISTRIBUIÇÃO SOCIOS #####################

            return RelatorioDist;

        }

        //private List<RelatorioDistMapa1> RelatorioDist2(List<RelatorioDistMapa1> RelatorioDist, List<Mapa1CentroCustoDTO> CENTROSCUSTO)
        //{
        //    var LinhaRelatDist = new RelatorioDistMapa1();
        //    var Nucleos = CENTROSCUSTO.GroupBy(x => x.CODNUCLEO)
        //           .Select(g => new
        //           {
        //               CODNUCLEO = g.Key,
        //               NUCLEO = g.FirstOrDefault()?.NUCLEO ?? "SEM DESCRIÇÃO",
        //           }).ToList();

        //    DataTable dtPivot = new DataTable();
        //    dtPivot.Columns.Add("ORIGEM");
        //    dtPivot.Columns.Add("ADMINISTRATIVO");
        //    dtPivot.Columns.Add("ADMINISTRATIVO ESPECIAL");
        //    dtPivot.Columns.Add("CÍVEL");
        //    dtPivot.Columns.Add("CÍVEL ESPECIAL");
        //    dtPivot.Columns.Add("CRIME");
        //    dtPivot.Columns.Add("CRIME ESPECIAL");
        //    dtPivot.Columns.Add("FAMÍLIA");
        //    dtPivot.Columns.Add("FAMÍLIA ESPECIAL");
        //    dtPivot.Columns.Add("TOTAL");

        //    //TOTALMAPA
        //    //foreach (var origem in RelatorioDist)
        //    //{
        //    //    var linha = dtPivot.NewRow();
        //    //    linha["ORIGEM"] = origem.ORIGEM;
        //    //    foreach (DataColumn col in dtPivot.Columns.Cast<DataColumn>().Skip(1))
        //    //        linha[col.ColumnName] = 0;

        //    //    foreach(var nucleos in Nucleos)
        //    //    {
        //    //        var reg = origem.CENTROSCUSTO.Where(x => x.NUCLEO == nucleos.NUCLEO).FirstOrDefault();
        //    //        if (dtPivot.Columns.Contains(reg.NUCLEO))
        //    //            linha[reg.NUCLEO] = reg.TOTALNUCLEO;
        //    //    }

        //    //    linha["TOTAL"] = origem.TOTALMAPA;
        //    //    dtPivot.Rows.Add(linha);


        //    //}




        //    return RelatorioDist;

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
