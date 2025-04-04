using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface TiposInterface
    {
        public ResponseDto CadastrarTipos(TiposDTO nucleo);
        public ResponseDto AtualizarTipos(TiposDTO nucleo);
        public ResponseDto DeletarTipos(int codnucleo);
        public ResponseDtoWithData<TiposDTO> GetAllTipos();
    }
}
