using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ContasPagarInterface
    {
        public ResponseDto SincPagar(string dtlancamento, string dtvencimento);
        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar();
        public ResponseDtoWithData<CPagarDTO> GetAllContasPagar(string dtinicial, string dtfinal);
        public Task<ResponseDto> SetarContaCalculo(int ID, bool setar);
        public Task<ResponseDto> SetarContaCalculoList(List<CPagarExlcuirDTO> exlcuirDTOs);
        public ResponseDto CadContasPagar(CPagarDTO cPagarDTO);
        public ResponseDto ExcluirConta(int ID);

    }
}
