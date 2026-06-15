namespace DottiWebAPI.DTOs
{
    public class ImpostosDTO
    {
        public string? CODIMPOSTO { get; set; }
        public string? DESCRICAO { get; set; }
        public string? ALIQUOTA { get; set; }
        public string? CGERENCIAL { get; set; }
        public string? DESCGER { get; set; }
        public bool RECEITAS { get; set; }
        public bool REPASSE { get; set; }
        public bool FUNDO { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? CODUSUARIOALT { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? DTALTERACAO { get; set; }
    }
}
