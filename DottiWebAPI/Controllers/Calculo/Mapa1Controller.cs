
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
        [Route("getallMapa1")]
        [Authorize]
        public ActionResult<Mapa1DTO> GetAllMapa1Async()
        {

            var Mapa1 = _CadMapa1.GetAllMapa1();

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

                var TotaisSeparadosCgerencial = Mapa1.Data.FirstOrDefault()?.TOTAIS
                .ToList();

                var CCustoSeparadosNucleo = Mapa1.Data.FirstOrDefault()?.CENTROSCUSTO.GroupBy(x => x.CODNUCLEO)
                        .ToList();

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

                return Ok(new { mapa1 = Relatorio , nucleos = Nucleos, nucleosheader = NucleosHeader });

                //var webreport = new WebReport();
                //var arquivoReport = Path.Combine(".\\Report", "Mapa1Report.frx");
                //var arquivoPDF = $"Mapa1-{DateTime.Now.Hour}{DateTime.Now.Minute}{DateTime.Now.Second}{DateTime.Now.Millisecond}.jpg";

                //webreport.Report.Load(arquivoReport);

                //webreport.Report.Dictionary.RegisterBusinessObject(Mapa1.Data.FirstOrDefault().TOTAIS, "LstReceitasTotais", 10, true);

                //webreport.Report.Save(arquivoReport);

                //webreport.Report.Prepare();

                //using MemoryStream stream = new MemoryStream();

                //ImageExport image = new ImageExport();
                //image.ImageFormat = ImageExportFormat.Jpeg;
                //image.JpegQuality = 90; // Ajustar a qualidade da imagem
                //image.Resolution = 100; // Definir a resolução
                //image.SeparateFiles = false;

                //webreport.Report.Export(image, stream);

                //stream.Flush();

                //ByteReport = stream.ToArray();

                //System.IO.File.WriteAllBytes(Path.Combine(".\\Report", arquivoPDF), ByteReport);
                //System.IO.File.Delete(Path.Combine(".\\Report", arquivoPDF));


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
    }
}
