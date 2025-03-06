using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface DiariasEventosInterface
    {
        public ResponseDto CadastrarDiariasEventos(DiariasEventosDTO usuario);
        public ResponseDto AtualizarDiariasEventos(DiariasEventosDTO usuario);
        public ResponseDto DeletarDiariasEventos(string DiariasAusencia);
        public ResponseDtoWithData<DiariasEventosDTO> GetAllDiariasEventos();
        public ResponseDtoWithData<DiariasEventosDTO> GetAllDiariasEventos(bool aprovacao);
        public ResponseDto AprovarDiariasEventos(List<DiariasEventosDTO> diarias);
        public ResponseDto ReprovarDiariasEventos(List<DiariasEventosDTO> diarias);
    }
}
