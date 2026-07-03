using System.ComponentModel.DataAnnotations.Schema;

namespace DottiWebAPI.DTOs
{
    public class CPagarDTO
    {
        public int ID { get; set; }
        public bool DELETED { get; set; }
        public int TITULO { get; set; }
        public bool EXCLUIRCALCULO { get; set; }
        public int COD_BANCO { get; set; }
        public string? NOME_BANCO { get; set; }
        public string? DTLANCAMENTO { get; set; }
        public string? DTVENCIMENTO { get; set; }
        public string? DTBAIXA { get; set; }
        public string? FORNECEDOR { get; set; }
        public string? DOCUMENTO { get; set; }
        public string? CONTADRE { get; set; }
        public string? CONTA_DRE { get; set; }
        public string? COMPLEMENTO { get; set; }
        public string? VBRUTO { get; set; }
        public string? FPAGAMENTO { get; set; }
        public string? CANCELADO { get; set; }
        public string? MOTIVOCANC { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public bool UPDATE { get; set; }
    }

    public class CPagarMdbDTO
    {
        public int Titulo { get; set; }
        public int Cod_Banco { get; set; }
        public string? Nome_Banco { get; set; }
        public string? DataLancamento { get; set; }
        public string? DataVencimento { get; set; }
        public string? DataBaixa { get; set; }
        public string? Fornecedor { get; set; }
        public string? Documento { get; set; }
        public string? ContaDre { get; set; }
        public string? Complemento { get; set; }
        public string? ValorBruto { get; set; }
        public string? FormaPagamento { get; set; }
        public string? Cancelado { get; set; }
        public string? MotivoCancelamento { get; set; }
        public bool DELETED { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
    }

    public class CPagarExlcuirDTO
    {
        public int id { get; set; }// id do registro que será excluído
        public bool excluircalculo { get; set; }// indica se o registro deve ser excluído do cálculo, true para excluir, false para não excluir
    }

}
