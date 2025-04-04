using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface SociosInterface
    {
        public ResponseDto CadastrarSocios(SociosDTO socio);
        public ResponseDto AtualizarSocios(SociosDTO socio);
        public ResponseDto DeletarSocios(string codsocio);
        public ResponseDtoWithData<SociosDTO> GetAllSocios();//getallParticipacoes
        public ResponseDtoWithData<ParticipacaoDTO> getallParticipacoes(int CODSOCIO);
        public ResponseDtoWithData<HParticipacaoDTO> getallHParticipacoes(int CODSOCIO);
    }
}
