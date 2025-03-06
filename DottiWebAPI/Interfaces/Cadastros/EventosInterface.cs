using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface EventosInterface
    {
        public ResponseDto CadastrarEventos(EventosDTO eventos);
        public ResponseDto AtualizarEventos(EventosDTO eventos);
        public ResponseDto DeletarEventos(string codevento);
        public ResponseDtoWithData<EventosDTO> GetAllEventos();
    }
}
