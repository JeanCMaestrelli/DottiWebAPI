using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface GruposInterface
    {
        public ResponseDto CadastrarGrupos(GruposDTO grupo);
        public ResponseDto AtualizarGrupos(GruposDTO grupo);
        public ResponseDto DeletarGrupos(int codgrupo);
        public ResponseDtoWithData<GruposDTO> GetAllGrupos();
    }
}
