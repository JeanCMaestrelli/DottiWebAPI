using System.Text.RegularExpressions;

namespace DottiWebAPI.DTOs
{
    public class SociosDTO
    {
        public int CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public string? EMAIL { get; set; }
        public string? WHATSAPP { get; set; }
        public string? DATAINICIO { get; set; }
        public string? ATIVO { get; set; }
        public int CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public int CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
        public bool ADIANTAMENTO { get; set; }
        public List<ParticipacaoDTO>? PARTICIPACAO { get; set; }
    }

    public class BuscarSociosMapas
    {
        public List<int>? CODSOCIOS { get; set; }
        public string? DATAINICIAL { get; set; }
        public string? DATAFINAL { get; set; }
    }

    public class SocioComPeriodosDTO
    {
        public int CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public List<PeriodoDTO>? PERIODOS { get; set; }
    }

    public class PeriodoDTO
    {
        public int CODMAPA { get; set; }
        public int CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public string? PERIODO { get; set; } // Ex: "03/2025"
    }

}
