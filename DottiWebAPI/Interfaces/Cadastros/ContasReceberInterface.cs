using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ContasReceberInterface
    {
        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber();
        public ResponseDto SincReceber(string dtlancamento, string dtvencimento);
    }
}
