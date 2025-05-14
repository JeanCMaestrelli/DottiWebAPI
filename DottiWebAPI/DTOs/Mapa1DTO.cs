namespace DottiWebAPI.DTOs
{
    public class Mapa1DTO
    {
        public string? CODIGO {  get; set; }
        public string? DTINICIAL { get; set; }
        public string? DTFINAL { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
    }

    public class Mapa1CentroCustoDTO
    {
        public string? CODIGO { get; set; }
        public int CODMAPA1 { get; set; }
        public string? CGERENCIAL { get; set; }
        public string? CODIMPOSTO { get; set; }
        public string? IMPOSTO { get; set; }
        public string? CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
        public decimal VALOR { get; set; }
        public decimal PORCENT { get; set; }
        public string? PORCENTF { get; set; }
        public string? VALORFORMAT { get; set; }
    }

    public class Mapa1TotaisDTO
    {
        public string? CODIGO { get; set; }
        public int CODMAPA1 { get; set; }
        public string? CGERENCIAL { get; set; }
        public string? DESCRICAO { get; set; }
        public string? CODIMPOSTO { get; set; }
        public string? IMPOSTO { get; set; }
        public decimal PARTIC { get; set; }
        public string? PARTICF { get; set; }
        public decimal TOTAIS { get; set; }
        public string? VALORFORMAT { get; set; }
    }

    class RelatorioMapa1
    {
        public string? CODIGO { get; set; } = "";
        public string? CGERENCIAL { get; set; }
        public string? HISTORICO { get; set; }
        public string? PARTICF { get; set; }
        public string? VALORFORMAT { get; set; }
        public List<RelatorioCentrosCustoDTO>? CENTROSCUSTO { get; set; } = new List<RelatorioCentrosCustoDTO>();

    }
    public class RelatorioCentrosCustoDTO
    {
        public string? CODIGO { get; set; } = "";
        public string? CGERENCIAL { get; set; } = "";
        public string? CODIMPOSTO { get; set; } = "";
        public string? IMPOSTO { get; set; } = "";
        public string? CODNUCLEO { get; set; } = "";
        public string? NUCLEO { get; set; } = "";
        public string? PORCENTF { get; set; } = "";
        public string? VALORFORMAT { get; set; } = "";
    }
}
