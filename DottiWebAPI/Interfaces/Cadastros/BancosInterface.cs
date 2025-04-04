using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface BancosInterface
    {
        public ResponseDto CadastrarBancos(BancosDTO usuario);
        public ResponseDto AtualizarBancos(BancosDTO usuario);
        public ResponseDto DeletarBancos(int codbanco);
        public ResponseDtoWithData<BancosDTO> GetAllBancos();
    }
}
