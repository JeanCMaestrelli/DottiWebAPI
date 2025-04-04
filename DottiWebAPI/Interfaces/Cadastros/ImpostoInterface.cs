using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ImpostoInterface
    {
        public ResponseDto CadastrarImpostos(ImpostosDTO usuario);
        public ResponseDto AtualizarImpostos(ImpostosDTO usuario);
        public ResponseDto DeletarImpostos(int TiposAusencia);
        public ResponseDtoWithData<ImpostosDTO> GetAllImpostos();
    }
}
