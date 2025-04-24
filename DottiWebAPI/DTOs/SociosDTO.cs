using System.Text.RegularExpressions;

namespace DottiWebAPI.DTOs
{
    public class SociosDTO
    {
        public string? CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public string? EMAIL { get; set; }
        public string? DATAINICIO { get; set; }
        public string? ATIVO { get; set; }
        public int CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public int CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
        public bool ADIANTAMENTO { get; set; }
        public List<ParticipacaoDTO>? PARTICIPACAO { get; set; }
    }
}
