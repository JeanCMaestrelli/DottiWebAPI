using DocumentFormat.OpenXml.InkML;
using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ContasReceberInterface
    {
        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber();
        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber(string datainicial, string datafinal);
        public ResponseDto SincReceber(string dtlancamento, string dtvencimento);
        public ResponseDto ExcluirConta(int ID);
        public ResponseDto SetarContaCalculo(int ID, bool setar);
        public ResponseDto UpdateContasReceber(CReceberDTO conta);
    }
}
