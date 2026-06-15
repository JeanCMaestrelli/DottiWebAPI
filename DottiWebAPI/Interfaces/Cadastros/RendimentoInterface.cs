using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface RendimentosInterface
    {
        public ResponseDto CadastrarRendimentos(RendimentosDTO usuario);
        public ResponseDto AtualizarRendimentos(RendimentosDTO usuario);
        public ResponseDto DeletarRendimentos(int codbanco);
        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentos();
        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentos(string datainicial, string datafinal);
        public ResponseDtoWithData<RendimentosDTO> GetAllRendimentosLegado(string datainicial, string datafinal);
    }
}
