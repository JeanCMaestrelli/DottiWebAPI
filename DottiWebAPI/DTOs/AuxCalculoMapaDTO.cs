namespace DottiWebAPI.DTOs
{
    public class AuxCalculoMapaDTO
    {
        public string? queryInsertIntoMAPA1 {  get; set; } = "insert into MAPA1 " +
                        "(DTINICIAL,DTFINAL,CODUSUARIOCAD,DTCRIACAO) " +
                        "values " +
                        "(@DTINICIAL,@DTFINAL,@CODUSUARIOCAD,@DTCRIACAO); " +
                        "SELECT SCOPE_IDENTITY() AS CODIGO;";
        public string? insertTotais { get; set; } = @"INSERT INTO MAPA1TOTAIS 
                        (CODMAPA1, CGERENCIAL,PARTIC,TOTAIS, CODIMPOSTO, IMPOSTO)
                        VALUES 
                        (@CODMAPA1, @CGERENCIAL, @PARTIC, @TOTAIS, @CODIMPOSTO, @IMPOSTO);";
        public string? insertCcusto { get; set; } = @"INSERT INTO MAPA1CCUSTO 
                        (CODMAPA1, CGERENCIAL, CODNUCLEO, NUCLEO, VALOR, PORCENT, CODIMPOSTO, IMPOSTO)
                        VALUES 
                        (@CODMAPA1, @CGERENCIAL, @CODNUCLEO, @NUCLEO, @VALOR, @PORCENT, @CODIMPOSTO, @IMPOSTO);";

        public string? queryImpostos = @"SELECT CIMPOSTOS.CODIMPOSTO,
                                CIMPOSTOS.DESCRICAO,
                                CIMPOSTOS.ALIQUOTA,
                                CIMPOSTOS.CGERENCIAL,
                                CIMPOSTOS.RECEITAS,
                                CIMPOSTOS.REPASSE,
                                CIMPOSTOS.FUNDO,
                                CGERENCIAL.DESCRICAO AS DESCGER,
                                CIMPOSTOS.CODUSUARIOCAD,
                                CIMPOSTOS.DTCRIACAO,
                                CIMPOSTOS.CODUSUARIOALT,
                                CIMPOSTOS.DTALTERACAO
                                FROM CIMPOSTOS
                                LEFT JOIN CGERENCIAL ON
                                CIMPOSTOS.CGERENCIAL = CGERENCIAL.CGERENCIAL
                                WHERE NOT CIMPOSTOS.CGERENCIAL IS NULL
                                ORDER BY CIMPOSTOS.CGERENCIAL;";



        public int CodNovoMapa { get; set; }
        
        
        public decimal TotalDistribuir { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoResultadoLiquidoDistribuir { get; set; } = new List<Mapa1CentroCustoDTO>();

        public List<AuxCentrosCustoDTO> CentrosCusto { get; set; } = new List<AuxCentrosCustoDTO>();
        public List<ImpostosDTO> lstImpostos { get; set; } = new List<ImpostosDTO>();


        public List<CReceberDTO> lstNotasEmitidas { get; set; } = new List<CReceberDTO>();
        public decimal TotalNotasEmitidasSemRepasse { get; set; }
        public decimal TotalNotasEmitidas { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoNotasEmitidas { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalNotasEmitidasLiq { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoNotasEmitidasLiq { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalNotasBloqueadas { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoNotasBloqueadas { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalNotasLiberadas { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoNotasLiberadas { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalReceitaBruta { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoReceitaBruta { get; set; } = new List<Mapa1CentroCustoDTO>();

        public decimal TotalOutrasReceitas { get; set; }
        public List<OutrasReceitasDTO> OutrasReceitas { get; set; } = new List<OutrasReceitasDTO>();


        public decimal TotalRepasse { get; set; }
        public decimal RepasseLiquido { get; set; }
        public decimal ImpostosSobreRepasse { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoRepasse { get; set; } = new List<Mapa1CentroCustoDTO>();


        public List<Mapa1TotaisDTO> TotalImpostosSobreReceitaBruta { get; set; } = new List<Mapa1TotaisDTO>();
        public List<Mapa1CentroCustoDTO> CentrosCustoImpostosSobreReceitaBruta { get; set; } = new List<Mapa1CentroCustoDTO>();


        public List<Mapa1TotaisDTO>  totalizadorImpostos { get; set; } = new List<Mapa1TotaisDTO>();
        public List<Mapa1CentroCustoDTO> totalizadorImpostosCCusto { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalContasPagar { get; set; }
        public List<Mapa1CentroCustoDTO> TotalContasPagarCentrosCusto { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalReceitaLiquida { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoReceitaLiquida { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalResultadoLiquido { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoResultadoLiquido { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalFundoReservaGestaoAluguel { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoFundoReservaGestaoAluguel { get; set; } = new List<Mapa1CentroCustoDTO>();

        public List<Mapa1CentroCustoDTO> CentrosCustoFundoCusteioDespesasExtra { get; set; } = new List<Mapa1CentroCustoDTO>();


        public decimal TotalDistribuirFundoComum { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoTotalDistribuirFundoComum { get; set; } = new List<Mapa1CentroCustoDTO>();

        public decimal TotalDistribuirNucleos { get; set; }
        public List<Mapa1CentroCustoDTO> CentrosCustoTotalDistribuirNucleos { get; set; } = new List<Mapa1CentroCustoDTO>();
    }

    public class AuxCentrosCustoDTO
    {
        public string? CODNUCLEO { get; set; }
        public string? NUCLEO { get; set; }
    }
    
}
