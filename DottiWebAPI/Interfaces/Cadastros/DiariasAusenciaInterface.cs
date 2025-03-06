using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface DiariasAusenciaInterface
    {
        public ResponseDto CadastrarDiariasAusencia(DiariasAusenciaDTO usuario);
        public ResponseDto AtualizarDiariasAusencia(DiariasAusenciaDTO usuario);
        public ResponseDto DeletarDiariasAusencia(string DiariasAusencia);
        public ResponseDtoWithData<DiariasAusenciaDTO> GetAllDiariasAusencia();
        public ResponseDtoWithData<DiariasAusenciaDTO> GetAllDiariasAusencia(bool aprovacao = true);
        public ResponseDto AprovarDiariasAusencia(List<DiariasAusenciaDTO> diarias);
        public ResponseDto ReprovarDiariasAusencia(List<DiariasAusenciaDTO> diarias);
    }
}
