using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface CpjInterface
    {
        public ResponseDto CadastrarCpj(CpjDTO cpj);
        public ResponseDto AtualizarCpj(CpjDTO cpj);
        public ResponseDto DeletarCpj(int codcpj);
        public ResponseDtoWithData<CpjDTO> GetAllCpj();
    }
}
