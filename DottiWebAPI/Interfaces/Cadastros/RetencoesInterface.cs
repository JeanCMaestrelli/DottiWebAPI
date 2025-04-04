using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface RetencoesInterface
    {
        public ResponseDto CadastrarRetencoes(RetencoesDTO adiantamento);
        public ResponseDto AtualizarRetencoes(RetencoesDTO adiantamento);
        public ResponseDto DeletarRetencoes(int codretencao);
        public ResponseDtoWithData<RetencoesDTO> GetAllRetencoes();
    }
}
