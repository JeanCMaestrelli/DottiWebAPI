using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface FundosReservaInterface
    {
        public ResponseDto CadastrarFundosReserva(FundosReservaDTO adiantamento);
        public ResponseDto AtualizarFundosReserva(FundosReservaDTO adiantamento);
        public ResponseDto DeletarFundosReserva(int codretencao);
        public ResponseDtoWithData<FundosReservaDTO> GetAllFundosReserva();
    }
}
