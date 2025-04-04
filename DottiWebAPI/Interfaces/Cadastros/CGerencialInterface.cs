using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface CGerencialInterface
    {
        public ResponseDto CadastrarCGerencial(CGerencialDTO CGerencial);
        public ResponseDto AtualizarCGerencial(CGerencialDTO CGerencial);
        public ResponseDto DeletarCGerencial(int codCGerencial);
        public ResponseDtoWithData<CGerencialDTO> GetAllCGerencial();
    }
}
