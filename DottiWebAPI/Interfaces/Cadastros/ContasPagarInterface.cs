using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ContasPagarInterface
    {
        public ResponseDto SincPagar(string dtlancamento, string dtvencimento);
        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar();
        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar(string dtinicial, string dtfinal);
    }
}
