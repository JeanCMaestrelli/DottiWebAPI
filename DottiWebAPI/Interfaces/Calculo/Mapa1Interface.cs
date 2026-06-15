using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Calculo
{
    public interface Mapa1Interface
    {
        public ResponseDto CadastrarMapa1(Mapa1DTO usuario);
        public ResponseDto CadastrarMapa1Legado(Mapa1DTO usuario);
        public ResponseDto AtualizarMapa1(Mapa1DTO usuario);
        public ResponseDto DeletarMapa1(int codbanco);
        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1(string datainicial, string datafinal);
        public ResponseDtoWithData<Mapa1Participacoes> GetAllMapa1(int codigo);
        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1Legado(string datainicial, string datafinal);
        public ResponseDtoWithData<Mapa1Participacoes> GetAllMapa1Legado(int codigo);
        public ResponseDto FecharMapa(Mapa1DTO Mapa1);
        public ResponseDto FecharMapaLegado(Mapa1DTO Mapa1);
        public ResponseDto ReabrirMapa(Mapa1DTO Mapa1);
        public ResponseDto ReabrirMapaLegado(Mapa1DTO Mapa1);
        public ResponseDto DeletarMapa1Legado(int codbanco);
        public ResponseDtoWithData<RelatorioMapa1AnualDTO> GetReceitaAnual(string datainicial, string datafinal);
        public ResponseDtoWithData<RelatorioMapa1AnualDTO> GetReceitaAnualLegado(string datainicial, string datafinal);
    }
}
