using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface ProvisoesInterface
    {
        public ResponseDto CadastrarProvisoes(ProvisoesDTO usuario);
        public ResponseDto AtualizarProvisoes(ProvisoesDTO usuario);
        public ResponseDto DeletarProvisoes(int codprovisao);
        public ResponseDtoWithData<ProvisoesDTO> GetAllProvisoes();
        public ResponseDtoWithData<ProvisoesDTO> GetAllProvisoes(string datainicial, string datafinal);
    }
}
