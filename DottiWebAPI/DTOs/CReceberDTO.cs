using System.ComponentModel.DataAnnotations.Schema;

namespace DottiWebAPI.DTOs
{
    public class CReceberDTO
    {
        public int ID { get; set; }
        public bool DELETED { get; set; }
        public bool EXCLUIRCALCULO { get; set; }
        public string? NF { get; set; }
        public int TITULO { get; set; }
        public string? EMISSAONF { get; set; }
        public string? DTLANCAMENTO { get; set; }
        public string? CLIENTE { get; set; }
        public string? DTVENCIMENTO { get; set; }
        public string? DTBAIXA { get; set; }
        public string? DOCUMENTO { get; set; }
        public string? CONTADRE { get; set; }
        public string? CONTA_DRE { get; set; }
        public string? COMPLEMENTO { get; set; }
        public string? VBRUTO { get; set; }
        public string? VALOR { get; set; }
        public string? CENTROCUSTO { get; set; }
        public string? PORCCENTROCUSTO { get; set; }
        public string? DESCRICAOCC { get; set; }
        public string? VALORCC { get; set; }
        public string? FPAGAMENTO { get; set; }
        public string? CANCELADO { get; set; }
        public string? MOTIVOCANC { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? CODUSUARIOCAD { get; set; }
    }

    public class CReceberMdbDTO
    {
        public string? NF { get; set; }
        public bool DELETED { get; set; }
        public int Titulo { get; set; }
        public string? EmissaoNF { get; set; }
        public string? DataLancamento { get; set; }
        public string? Cliente { get; set; }
        public string? DataVencimento { get; set; }
        public string? DataBaixa { get; set; }
        public string? Documento { get; set; }
        public string? ContaDre { get; set; }
        public string? Complemento { get; set; }
        public string? ValorBruto { get; set; }
        public string? Valor { get; set; }
        public string? CentroDeCusto { get; set; }
        public string? PercentCentroDeCusto { get; set; }
        public string? DescricaoCC { get; set; }
        public string? ValorCC { get; set; }
        public string? FormaPagamento { get; set; }
        public string? Cancelado { get; set; }
        public string? MotivoCancelamento { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? CODUSUARIOCAD { get; set; }
    }
}
