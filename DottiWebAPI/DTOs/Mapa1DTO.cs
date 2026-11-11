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
        public bool FECHADO { get; set; }
        public bool ESCOLHIDO { get; set; }
        public bool REABRIR { get; set; }
        public string? IR_FAIXAS { get; set; }
        public bool? IR_FAIXAS_ESTIMADAS { get; set; }
    }

    public class MapaIndDTO
    {
        public string? CODIGO { get; set; }
        public string? DTINICIAL { get; set; }
        public string? DTFINAL { get; set; }
        public string? PERIODO { get; set; }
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

    public class Mapa1DistDTO
    {
        public int CODIGO { get; set; }
        public int CODMAPA1 { get; set; }
        public int CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public int ADIANTAMENTO { get; set; }
        public int CODGRUPO { get; set; }
        public string? GRUPO { get; set; }
        public decimal PORCENTAGEM { get; set; }
        public string? PORCENTF { get; set; }
        public decimal TOTAIS { get; set; }
        public string? VALORFORMAT { get; set; }
        public string? ORIGEM { get; set; }
    }

    public class Mapa1DistCCDTO
    {
        public int CODIGO { get; set; }
        public int CODMAPA1 { get; set; }
        public int CODSOCIO { get; set; }
        public int CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
        public decimal VALOR { get; set; }
        public string? VALORFORMAT { get; set; }
        public int STEP { get; set; }
        public decimal PORCENT { get; set; }
        public string? PORCENTF { get; set; }
        public string? ORIGEM { get; set; }

    }

    public class Mapa2DistDTO
    {
        public int CODIGO { get; set; }
        public int CODMAPA2 { get; set; }
        public int CODSOCIO { get; set; }
        public string? NOME { get; set; }
        public int ADIANTAMENTO { get; set; }
        public int CODGRUPO { get; set; }
        public string? GRUPO { get; set; }
        public decimal PORCENTAGEM { get; set; }
        public string? PORCENTF { get; set; }
        public decimal TOTAIS { get; set; }
        public string? VALORFORMAT { get; set; }
    }

    public class Mapa2DistCCDTO
    {
        public int CODIGO { get; set; }
        public int CODMAPA2 { get; set; }
        public int CODSOCIO { get; set; }
        public int CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
        public decimal VALOR { get; set; }
        public string? VALORFORMAT { get; set; }
        public int STEP { get; set; }
        public decimal PORCENT { get; set; }
        public string? PORCENTF { get; set; }

    }

    public class RelatorioMapa1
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

    public class RelatorioDistMapa1
    {
        public string? CODIGO { get; set; } = "";
        public string? CODGRUPO { get; set; }
        public string? GRUPO { get; set; }
        public string? CODSOCIO { get; set; }
        public string? SOCIO { get; set; }
        public string? PARTICF { get; set; }
        public decimal VALOR { get; set; }
        public string? VALORFORMAT { get; set; }
        public string? ORIGEM { get; set; }
        public string? TOTALMAPA { get; set; }
        public string? DESCMAPA { get; set; }
        public int? ADIANTAMENTO { get; set; }
        public string? VALORADIANT { get; set; } = "-";
        public string? TOTALCOMADIANT { get; set; } = "-";
        public string? RETENCAOIR { get; set; } = "-";
        public string? VALORPAGAR { get; set; } = "-";

        public List<RelatorioDistCentrosCustoDTO>? CENTROSCUSTO { get; set; } = new List<RelatorioDistCentrosCustoDTO>();

    }

    public class RelatorioDistCentrosCustoDTO
    {
        public string? CODIGO { get; set; } = "";
        public string? CODSOCIO { get; set; } = "";
        public string? CODNUCLEO { get; set; } = "";
        public string? NUCLEO { get; set; } = "";
        public string? TOTALNUCLEO { get; set; } = "";
        public string? PORCENTF { get; set; } = "";
        public string? VALORFORMAT { get; set; } = "";
    }

    public class RelMapaIndDTO
    {
        public string? CODIGO { get; set; } = "";
        public string? GRUPO { get; set; }
        public string? CODSOCIO { get; set; }
        public string? SOCIO { get; set; }
        public string? PARTICF { get; set; }
        public string? VALORFORMAT { get; set; }
        public List<RelMapaIndCentrosCustoDTO>? CENTROSCUSTO { get; set; } = new List<RelMapaIndCentrosCustoDTO>();

    }

    public class RelMapaIndCentrosCustoDTO
    {
        public string? CODIGO { get; set; } = "";
        public string? CODSOCIO { get; set; } = "";
        public string? CODNUCLEO { get; set; } = "";
        public string? NUCLEO { get; set; } = "";
        public string? PORCENTF { get; set; } = "";
        public string? VALORFORMAT { get; set; } = "";
    }

    public class RelatorioMapa1AnualDTO
    {
        public List<RelMapa1AnualDTO> Relatorio { get; set; } = new();
        public List<RelMapa1AnualCCDTO> TotalCentosCusto { get; set; } = new();

    }

    public class RelMapa1AnualDTO
    {

        public int Codigo { get; set; }
        public string? DtInicial { get; set; }
        public string? DtFinal { get; set; }
        public bool Fechado { get; set; }
        public bool Escolhido { get; set; }
        public List<RelMapa1AnualCCDTO> CentrosCusto { get; set; } = new();

    }

    public class RelMapa1AnualCCDTO
    {
        public int CodMapa1 { get; set; }
        public string? CGerencial { get; set; }
        public int CodNucleo { get; set; }
        public string? Nucleo { get; set; }
        public decimal Valor { get; set; }
        public string? ValorFormat { get; set; }
        public decimal Porcent { get; set; }
        public string? Porcentf { get; set; }
    }


}
