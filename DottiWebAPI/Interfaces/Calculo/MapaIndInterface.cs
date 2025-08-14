using DottiWebAPI.DTOs;
using static DottiWebAPI.Controllers.MapaIndController;

namespace DottiWebAPI.Interfaces.Calculo
{
    public interface MapaIndInterface
    {
        public ResponseDtoWithData<MapaIndDTO> BuscarPeriodoMapas(string datainicial, string datafinal);
        public ResponseDtoWithData<SocioComPeriodosDTO> BuscarSociosPeriodos(BuscarSociosMapas codigo);
        public ResponseDtoWithData<Mapa1Participacoes> GetMapaInd(int codigo,int codsocio);

    }
}
