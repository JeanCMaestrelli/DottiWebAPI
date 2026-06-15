using AutoMapper.Internal;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Calculo;
using FastReport.Export.PdfSimple;
using FastReport.Web;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Utilities;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace DottiWebAPI.Services
{
    public class PdfService
    {
        private readonly MapaIndInterface _CadMapaInd;
        private readonly Mapa1Interface _CadMapa1;
        public PdfService(MapaIndInterface CadMapa1Interface, Mapa1Interface CadMapa1)
        {
            _CadMapaInd = CadMapa1Interface;
            _CadMapa1 = CadMapa1;
        }
        
        public ResponseDtoWithData<string> gerarArquivoPdfServidor(int codigo, int codsocio )
        {
            try
            {
                var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);

                if (Mapa1.IsOk)
                {
                    var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                    var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                    var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                    var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                    var M = Mapa1.Data.FirstOrDefault().MAPA1;

                    var Relatorio = RelatorioGeral1(TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio1Dist = RelatorioDist1(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                    var Adiant = new List<AdiantamentosDTO>();

                    if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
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
                            $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                            $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                        if (Adiant.Count() > 0)
                        {
                            foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                            {
                                v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                {
                                    c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                }
                            }
                        }
                    }

                    var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";


                    byte[] ByteReport;
                    var webreport = new WebReport();
                    var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                    var arquivoPDF = $"RELATORIO_{Relatorio1Dist.FirstOrDefault().SOCIO}_{DateTime.Now.ToString("dd_MM_yyyy")}.pdf";
                    webreport.Report.Load(arquivoReport);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist, "LstRelatorioDist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio2Dist, "LstRelatorio2Dist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist.FirstOrDefault().CENTROSCUSTO, "LstCentrosCusto", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Adiant, "LstAdiantamentos", 10, true);
                    webreport.Report.SetParameterValue("Socio", Relatorio1Dist.FirstOrDefault().SOCIO);
                    webreport.Report.SetParameterValue("Periodo", periodo);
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

                    System.IO.File.WriteAllBytesAsync(filePath, ByteReport);

                    var a = new List<string>();
                    a.Add(filePath);
                    return new ResponseDtoWithData<string>
                    {
                        IsOk = true,
                        Data = a
                    };
                }
                else
                {
                    return new ResponseDtoWithData<string>
                    {
                        IsOk = false,
                        Error = Mapa1.Error
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<string>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public ResponseDtoWithData<string> gerarArquivoPdfServidorLegado(int codigo, int codsocio)
        {
            try
            {
                var Mapa1 = _CadMapaInd.GetMapaIndLegado(codigo, codsocio);

                if (Mapa1.IsOk)
                {
                    var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                    var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                    var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                    var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                    var M = Mapa1.Data.FirstOrDefault().MAPA1;

                    var Relatorio = RelatorioGeral1(TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio1Dist = RelatorioDist1(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                    var Adiant = new List<AdiantamentosDTO>();

                    if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
                    {
                        Adiant = Helper.DLookupLegado<AdiantamentosDTO>($@"SELECT 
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
                            $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                            $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                        if (Adiant.Count() > 0)
                        {
                            foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                            {
                                v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                {
                                    c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                }
                            }
                        }
                    }

                    var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";


                    byte[] ByteReport;
                    var webreport = new WebReport();
                    var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                    var arquivoPDF = $"RELATORIO_{Relatorio1Dist.FirstOrDefault().SOCIO}_{DateTime.Now.ToString("dd_MM_yyyy")}.pdf";
                    webreport.Report.Load(arquivoReport);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist, "LstRelatorioDist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio2Dist, "LstRelatorio2Dist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist.FirstOrDefault().CENTROSCUSTO, "LstCentrosCusto", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Adiant, "LstAdiantamentos", 10, true);
                    webreport.Report.SetParameterValue("Socio", Relatorio1Dist.FirstOrDefault().SOCIO);
                    webreport.Report.SetParameterValue("Periodo", periodo);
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

                    System.IO.File.WriteAllBytesAsync(filePath, ByteReport);

                    var a = new List<string>();
                    a.Add(filePath);
                    return new ResponseDtoWithData<string>
                    {
                        IsOk = true,
                        Data = a
                    };
                }
                else
                {
                    return new ResponseDtoWithData<string>
                    {
                        IsOk = false,
                        Error = Mapa1.Error
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<string>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }




        public ResponseDtoWithData<byte> gerarArquivoPdfBytes(int codigo, int codsocio)
        {
            try
            {
                var Mapa1 = _CadMapaInd.GetMapaInd(codigo, codsocio);
                var mapaAll =  _CadMapa1.GetAllMapa1(codigo);

                if (Mapa1.IsOk && mapaAll.IsOk)
                {
                    var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                    var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                    var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                    var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                    var M = Mapa1.Data.FirstOrDefault().MAPA1;

                    var Relatorio = RelatorioGeral1(TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio1Dist = RelatorioDist1(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                    var Adiant = new List<AdiantamentosDTO>();

                    if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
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
                            $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                            $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                        if (Adiant.Count() > 0)
                        {
                            foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                            {
                                v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                {
                                    c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                }
                            }
                        }
                    }


                    var resultmap = mapaAll.Data.FirstOrDefault()?.DISTRIB.Where(x => x.CODGRUPO == 7 || x.CODGRUPO == 8).ToList() ?? new List<Mapa1DistDTO>();
                    var resultmap2 = mapaAll.Data.FirstOrDefault()?.DISTRIB2.Where(x => x.CODGRUPO == 7 || x.CODGRUPO == 8).ToList() ?? new List<Mapa2DistDTO>();

                    // Mapeia resultmap (Mapa1DistDTO) para RelatorioDistMapa1
                    var lista1 = resultmap
                        .Select(x => new RelatorioDistMapa1
                        {
                            CODSOCIO = x.CODSOCIO.ToString(),
                            GRUPO = x.GRUPO,
                            CODGRUPO = x.CODGRUPO.ToString(),
                            SOCIO = x.NOME.ToString(),
                            VALOR = x.TOTAIS,
                            VALORFORMAT = x.TOTAIS.ToString("N2", new CultureInfo("pt-BR"))
                        });

                    // Mapeia resultmap2 (Mapa2DistDTO) para RelatorioDistMapa1
                    var lista2 = resultmap2
                        .Select(x => new RelatorioDistMapa1
                        {
                            CODSOCIO = x.CODSOCIO.ToString(),
                            GRUPO = x.GRUPO,
                            CODGRUPO = x.CODGRUPO.ToString(),
                            SOCIO = x.NOME,
                            VALOR = x.TOTAIS,
                            VALORFORMAT = x.TOTAIS.ToString("N2", new CultureInfo("pt-BR"))
                        });

                    // Junta as duas listas já convertidas
                    var relatorioGrupos78 = lista1
                        .Concat(lista2)
                        .GroupBy(x => x.CODSOCIO)
                        .Select(g =>
                        {
                            var primeiro = g.FirstOrDefault();
                            var valorTotal = g.Sum(x => x.VALOR);

                            return new RelatorioDistMapa1
                            {
                                CODSOCIO = g.Key,
                                GRUPO = primeiro?.GRUPO,
                                CODGRUPO = primeiro?.CODGRUPO,
                                SOCIO = primeiro?.SOCIO,
                                VALOR = valorTotal,
                                VALORFORMAT = valorTotal.ToString("N2", new CultureInfo("pt-BR"))
                            };
                        })
                        .OrderBy(x => x.CODGRUPO)
                        .ToList();


                    var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";


                    byte[] ByteReport;
                    var webreport = new WebReport();
                    var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                    var arquivoPDF = $"RELATORIO_{Relatorio1Dist.FirstOrDefault().SOCIO}_{DateTime.Now.ToString("dd_MM_yyyy")}.pdf";
                    webreport.Report.Load(arquivoReport);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist, "LstRelatorioDist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio2Dist, "LstRelatorio2Dist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist.FirstOrDefault().CENTROSCUSTO, "LstCentrosCusto", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Adiant, "LstAdiantamentos", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(relatorioGrupos78, "LstRelatorioGrupos78", 10, true);
                    webreport.Report.SetParameterValue("Socio", Relatorio1Dist.FirstOrDefault().SOCIO);
                    webreport.Report.SetParameterValue("Periodo", periodo);
                    webreport.Report.Save(arquivoReport);
                    webreport.Report.Prepare();

                    using MemoryStream stream = new MemoryStream();
                    webreport.Report.Export(new PDFSimpleExport(), stream);
                    stream.Flush();
                    ByteReport = stream.ToArray();
                    webreport.Report.Clear();
                    webreport.Report.Dispose();
                    webreport.Report = null;

                    return new ResponseDtoWithData<byte>
                    {
                        IsOk = true,
                        Data = ByteReport.ToList()
                    };
                }
                else
                {
                    return new ResponseDtoWithData<byte>
                    {
                        IsOk = false,
                        Error = Mapa1.Error
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<byte>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
        
        public ResponseDtoWithData<byte> gerarArquivoPdfBytesLegado(int codigo, int codsocio)
        {
            try
            {
                var Mapa1 = _CadMapaInd.GetMapaIndLegado(codigo, codsocio);
                var mapaAll = _CadMapa1.GetAllMapa1Legado(codigo);

                if (Mapa1.IsOk && mapaAll.IsOk)
                {
                    var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                    var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                    var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                    var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                    var M = Mapa1.Data.FirstOrDefault().MAPA1;

                    var Relatorio = RelatorioGeral1(TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio1Dist = RelatorioDist1(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);
                    var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                    var Adiant = new List<AdiantamentosDTO>();

                    if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
                    {
                        Adiant = Helper.DLookupLegado<AdiantamentosDTO>($@"SELECT 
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
                            $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                            $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                        if (Adiant.Count() > 0)
                        {
                            foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                            {
                                v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                {
                                    c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                }
                            }
                        }
                    }


                    var resultmap = mapaAll.Data.FirstOrDefault()?.DISTRIB.Where(x => x.CODGRUPO == 7 || x.CODGRUPO == 8).ToList() ?? new List<Mapa1DistDTO>();
                    var resultmap2 = mapaAll.Data.FirstOrDefault()?.DISTRIB2.Where(x => x.CODGRUPO == 7 || x.CODGRUPO == 8).ToList() ?? new List<Mapa2DistDTO>();

                    // Mapeia resultmap (Mapa1DistDTO) para RelatorioDistMapa1
                    var lista1 = resultmap
                        .Select(x => new RelatorioDistMapa1
                        {
                            CODSOCIO = x.CODSOCIO.ToString(),
                            GRUPO = x.GRUPO,
                            CODGRUPO = x.CODGRUPO.ToString(),
                            SOCIO = x.NOME.ToString(),
                            VALOR = x.TOTAIS,
                            VALORFORMAT = x.TOTAIS.ToString("N2", new CultureInfo("pt-BR"))
                        });

                    // Mapeia resultmap2 (Mapa2DistDTO) para RelatorioDistMapa1
                    var lista2 = resultmap2
                        .Select(x => new RelatorioDistMapa1
                        {
                            CODSOCIO = x.CODSOCIO.ToString(),
                            GRUPO = x.GRUPO,
                            CODGRUPO = x.CODGRUPO.ToString(),
                            SOCIO = x.NOME,
                            VALOR = x.TOTAIS,
                            VALORFORMAT = x.TOTAIS.ToString("N2", new CultureInfo("pt-BR"))
                        });

                    // Junta as duas listas já convertidas
                    var relatorioGrupos78 = lista1
                        .Concat(lista2)
                        .GroupBy(x => x.CODSOCIO)
                        .Select(g =>
                        {
                            var primeiro = g.FirstOrDefault();
                            var valorTotal = g.Sum(x => x.VALOR);

                            return new RelatorioDistMapa1
                            {
                                CODSOCIO = g.Key,
                                GRUPO = primeiro?.GRUPO,
                                CODGRUPO = primeiro?.CODGRUPO,
                                SOCIO = primeiro?.SOCIO,
                                VALOR = valorTotal,
                                VALORFORMAT = valorTotal.ToString("N2", new CultureInfo("pt-BR"))
                            };
                        })
                        .OrderBy(x => x.CODGRUPO)
                        .ToList();


                    var periodo = $"{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[1]}/{Mapa1.Data.FirstOrDefault().MAPA1.DTINICIAL.Split("/")[2]}";


                    byte[] ByteReport;
                    var webreport = new WebReport();
                    var arquivoReport = Path.Combine(".\\Report", "MapaIndReport.frx");
                    var arquivoPDF = $"RELATORIO_{Relatorio1Dist.FirstOrDefault().SOCIO}_{DateTime.Now.ToString("dd_MM_yyyy")}.pdf";
                    webreport.Report.Load(arquivoReport);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio, "LstRelatorio", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist, "LstRelatorioDist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio2Dist, "LstRelatorio2Dist", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Relatorio1Dist.FirstOrDefault().CENTROSCUSTO, "LstCentrosCusto", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(Adiant, "LstAdiantamentos", 10, true);
                    webreport.Report.Dictionary.RegisterBusinessObject(relatorioGrupos78, "LstRelatorioGrupos78", 10, true);
                    webreport.Report.SetParameterValue("Socio", Relatorio1Dist.FirstOrDefault().SOCIO);
                    webreport.Report.SetParameterValue("Periodo", periodo);
                    webreport.Report.Save(arquivoReport);
                    webreport.Report.Prepare();

                    using MemoryStream stream = new MemoryStream();
                    webreport.Report.Export(new PDFSimpleExport(), stream);
                    stream.Flush();
                    ByteReport = stream.ToArray();
                    webreport.Report.Clear();
                    webreport.Report.Dispose();
                    webreport.Report = null;

                    return new ResponseDtoWithData<byte>
                    {
                        IsOk = true,
                        Data = ByteReport.ToList()
                    };
                }
                else
                {
                    return new ResponseDtoWithData<byte>
                    {
                        IsOk = false,
                        Error = Mapa1.Error
                    };
                }
            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<byte>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }




        public ResponseDtoWithData<byte> gerarArquivoPdfBytesAgrupado( List<PeriodoDTO> socios)
        {
            try 
            {
                var TotalSocios = new List<RelatorioDistMapa1>();

                foreach (var s in socios)
                {
                    var Mapa1 = _CadMapaInd.GetMapaInd(s.CODMAPA, s.CODSOCIO);

                    if (Mapa1.IsOk)
                    {
                        var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                        var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                        var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                        var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                        var M = Mapa1.Data.FirstOrDefault().MAPA1;

                        var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                        var Adiant = new List<AdiantamentosDTO>();

                        if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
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
                                $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                                $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                            if (Adiant.Count() > 0)
                            {
                                foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                                {
                                    v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                    foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                    {
                                        c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                    }
                                }
                            }
                        }

                        var Report = Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL").FirstOrDefault();

                        Report.DESCMAPA = s.PERIODO;

                        TotalSocios.Add(Report);

                    }
                    else
                    {
                        return new ResponseDtoWithData<byte>
                        {
                            IsOk = false,
                            Error = Mapa1.Error
                        };
                    }
                }

                var periodo = $"{socios.FirstOrDefault().PERIODO} à " +
                            $"{socios.LastOrDefault().PERIODO}";

                byte[] ByteReport;
                var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "MapaIndAgrupadoReport.frx");

                webreport.Report.Load(arquivoReport);
                webreport.Report.Dictionary.RegisterBusinessObject(TotalSocios, "LstTotalSocios", 10, true);
                webreport.Report.SetParameterValue("Socio", TotalSocios.FirstOrDefault().SOCIO);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                return new ResponseDtoWithData<byte>
                {
                    IsOk = true,
                    Data = ByteReport.ToList()
                };

            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<byte>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }

        public ResponseDtoWithData<byte> gerarArquivoPdfBytesAgrupadoLegado(List<PeriodoDTO> socios)
        {
            try
            {
                var TotalSocios = new List<RelatorioDistMapa1>();

                foreach (var s in socios)
                {
                    var Mapa1 = _CadMapaInd.GetMapaIndLegado(s.CODMAPA, s.CODSOCIO);

                    if (Mapa1.IsOk)
                    {
                        var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS.ToList();
                        var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO).ToList();

                        var TotaisdistSocios = Mapa1.Data.FirstOrDefault()?.DISTRIB.ToList();
                        var TotaisdistSociosCC = Mapa1.Data.FirstOrDefault()?.DISTRIBCC.GroupBy(x => x.CODNUCLEO).ToList();

                        var M = Mapa1.Data.FirstOrDefault().MAPA1;

                        var Relatorio2Dist = RelatorioDist2(TotaisdistSocios, TotaisdistSociosCC, TotaisSeparadosCgerencial, CCustoSeparadosNucleo);

                        var Adiant = new List<AdiantamentosDTO>();

                        if (Relatorio2Dist.FirstOrDefault().ADIANTAMENTO == 1)
                        {
                            Adiant = Helper.DLookupLegado<AdiantamentosDTO>($@"SELECT 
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
                                $"where CODSOCIO = '{Relatorio2Dist.FirstOrDefault().CODSOCIO}' AND " +
                                $"(DATA >= '{M.DTINICIAL}' and DATA < '{Convert.ToDateTime(M.DTFINAL).AddDays(1).ToString("dd/MM/yyyy")}')");

                            if (Adiant.Count() > 0)
                            {
                                foreach (var v in Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL"))
                                {
                                    v.VALOR = v.VALOR - Adiant.Sum(x => x.VALORD);

                                    foreach (var c in v.CENTROSCUSTO.Where(x => x.NUCLEO == "TOTAL"))
                                    {
                                        c.VALORFORMAT = v.VALOR.ToString("N2", new CultureInfo("pt-BR")) + "*";
                                    }
                                }
                            }
                        }

                        var Report = Relatorio2Dist.Where(x => x.ORIGEM == "TOTAL").FirstOrDefault();

                        Report.DESCMAPA = s.PERIODO;

                        TotalSocios.Add(Report);

                    }
                    else
                    {
                        return new ResponseDtoWithData<byte>
                        {
                            IsOk = false,
                            Error = Mapa1.Error
                        };
                    }
                }

                var periodo = $"{socios.FirstOrDefault().PERIODO} à " +
                            $"{socios.LastOrDefault().PERIODO}";

                byte[] ByteReport;
                var webreport = new WebReport();
                var arquivoReport = Path.Combine(".\\Report", "MapaIndAgrupadoReport.frx");

                webreport.Report.Load(arquivoReport);
                webreport.Report.Dictionary.RegisterBusinessObject(TotalSocios, "LstTotalSocios", 10, true);
                webreport.Report.SetParameterValue("Socio", TotalSocios.FirstOrDefault().SOCIO);
                webreport.Report.SetParameterValue("Periodo", periodo);
                webreport.Report.Save(arquivoReport);
                webreport.Report.Prepare();

                using MemoryStream stream = new MemoryStream();
                webreport.Report.Export(new PDFSimpleExport(), stream);
                stream.Flush();
                ByteReport = stream.ToArray();
                webreport.Report.Clear();
                webreport.Report.Dispose();
                webreport.Report = null;

                return new ResponseDtoWithData<byte>
                {
                    IsOk = true,
                    Data = ByteReport.ToList()
                };

            }
            catch (Exception ex)
            {
                return new ResponseDtoWithData<byte>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }




        public List<RelatorioMapa1> RelatorioGeral1(List<Mapa1TotaisDTO> TotaisSeparadosCgerencial, List<IGrouping<string?, Mapa1CentroCustoDTO>> CCustoSeparadosNucleo)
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

        public List<RelatorioDistMapa1> RelatorioDist1(List<Mapa1DistDTO> TotaisdistSocios,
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

        public List<RelatorioDistMapa1> RelatorioDist2(List<Mapa1DistDTO> TotaisdistSocios,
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
                LinhaRelatDist.VALOR = t.TOTAIS;
                LinhaRelatDist.ADIANTAMENTO = t.ADIANTAMENTO;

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
                LinhaCC.VALORFORMAT = item.VALORFORMAT + "*";
                LinhaCC.TOTALNUCLEO = item.TOTALMAPA == null ? "-" : item.TOTALMAPA + "*";
                LinhaCC.PORCENTF = "-";

                item.CENTROSCUSTO.Add(LinhaCC);
            }

            //################ RELATÓRIO DISTRIBUIÇÃO SOCIOS #####################

            return RelatorioDist;

        }

    }
}
