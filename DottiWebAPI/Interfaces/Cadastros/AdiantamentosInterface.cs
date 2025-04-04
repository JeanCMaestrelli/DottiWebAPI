using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface AdiantamentosInterface
    {
        public ResponseDto CadastrarAdiantamentos(AdiantamentosDTO adiantamento);
        public ResponseDto AtualizarAdiantamentos(AdiantamentosDTO adiantamento);
        public ResponseDto DeletarAdiantamentos(int codadiantamento);
        public ResponseDtoWithData<AdiantamentosDTO> GetAllAdiantamentos();
    }
}
