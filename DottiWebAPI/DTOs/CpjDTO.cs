namespace DottiWebAPI.DTOs
{
    public class CpjDTO
    {
        public string? CODCPJ {  get; set; }
        public string? CPJ { get; set; }
        public string? DESCRICAO { get; set; }
        public bool? ATIVO { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
    }
    public class CpjMariaDbDTO
    {
        public string? codigo { get; set; }
        public string? classificacao { get; set; }
        public string? descricao { get; set; }
        public bool? ATIVO { get; set; }
        public string? CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
    }
}
