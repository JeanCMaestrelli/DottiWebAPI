namespace DottiWebAPI.DTOs
{
    public class Mapa1Participacoes
    {
        public Mapa1DTO? MAPA1 { get; set; }
        public List<Mapa1TotaisDTO>? TOTAIS { get; set; }
        public List<Mapa1CentroCustoDTO>? CENTROSCUSTO { get; set; }
        public List<Mapa1DistDTO>? DISTRIB { get; set; }
        public List<Mapa1DistCCDTO>? DISTRIBCC { get; set; }
        public List<Mapa2DistDTO>? DISTRIB2 { get; set; }
        public List<Mapa2DistCCDTO>? DISTRIB2CC { get; set; }
    }
}
