using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ContasReceberInterface
    {
        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber();
        public ResponseDtoWithData<CReceberDTO> GetAllContasReceber(string datainicial, string datafinal); 
        public ResponseDto SincReceber(string dtlancamento, string dtvencimento);
        public List<T> DLookup<T>(string tableName, string whereCondition);
    }
}
