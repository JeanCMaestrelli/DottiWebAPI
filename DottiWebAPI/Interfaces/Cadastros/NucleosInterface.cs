using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface NucleosInterface
    {
        public ResponseDto CadastrarNucleos(NucleosDTO nucleo);
        public ResponseDto AtualizarNucleos(NucleosDTO nucleo);
        public ResponseDto DeletarNucleos(int codnucleo);
        public ResponseDtoWithData<NucleosDTO> GetAllNucleos();
    }
}
