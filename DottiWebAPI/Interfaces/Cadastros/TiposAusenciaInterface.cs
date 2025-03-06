using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface TiposAusenciaInterface
    {
        public ResponseDto CadastrarTiposAusencia(TiposAusenciaDTO usuario);
        public ResponseDto AtualizarTiposAusencia(TiposAusenciaDTO usuario);
        public ResponseDto DeletarTiposAusencia(string TiposAusencia);
        public ResponseDtoWithData<TiposAusenciaDTO> GetAllTiposAusencia();
    }
}
