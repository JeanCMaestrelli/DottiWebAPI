namespace DottiWebAPI.DTOs
{
    public class RelatorioCalcDTO
    {
        public string? CGERENCIAL { get; set; }
        public string? DESC_CONTA_GERENCIAL {  get; set; } = "-";
        public string? VALOR_CIVEL { get; set; } = "-";
        public string? VALOR_CRIME { get; set; } = "-";
        public string? VALOR_FAMILIA { get; set; } = "-";
        public string? VALOR_ADMINISTRATIVO { get; set; } = "-";
        public string? VALOR_REPASSE { get; set; } = "-";
        public string? VALOR_TOTAL { get; set; } = "-";
        public string? PORCENTAGEM { get; set; } = "-";
        public string? SUB_TOTOTAL { get; set; } = "-";
        public string? RETENCAO_IR { get; set; } = "-";
        public string? ADIANTAMENTO { get; set; } = "-";
        public string? VALOR_PAGAR { get; set; } = "-";

    }
}
