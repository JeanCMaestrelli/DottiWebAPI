namespace DottiWebAPI.DTOs
{
    public class ParticipacaoDTO
    {
        public int CODPART { get; set; }
        public int CODSOCIO { get; set; }
        public int? CODGRUPO { get; set; }
        public string? GRUPO { get; set; }
        public int STEP { get; set; }
        public string? PORCENTAGEM { get; set; }
        public int? CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
        public string? DATAINICIO { get; set; }
        public string? DATAFIM { get; set; }
        public int CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public int CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
        public bool DELETED { get; set; }
    }

    public class ParticipacaoViewDTO
    {
        public int CODSOCIO { get; set; }
        public int CODPART { get; set; }
        public string? NOME { get; set; }
        public int STEP { get; set; }
        public decimal PORCENTAGEM { get; set; }
        public int CODGRUPO { get; set; }
        public string? GRUPO { get; set; }
        public int CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
    }
}
