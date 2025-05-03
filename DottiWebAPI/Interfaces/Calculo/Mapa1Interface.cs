using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Calculo
{
    public interface Mapa1Interface
    {
        public ResponseDto CadastrarMapa1(Mapa1DTO usuario);
        public ResponseDto AtualizarMapa1(Mapa1DTO usuario);
        public ResponseDto DeletarMapa1(int codbanco);
        public ResponseDtoWithData<Mapa1DTO> GetAllMapa1();
        public ResponseDtoWithData<Mapa1Participacoes> GetAllMapa1(int codigo);
    }
}
