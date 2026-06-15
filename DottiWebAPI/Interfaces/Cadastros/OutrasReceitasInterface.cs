using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface OutrasReceitasInterface
    {
        public ResponseDto CadastrarOutrasReceitas(OutrasReceitasDTO OutrasReceitas);
        public ResponseDto AtualizarOutrasReceitas(OutrasReceitasDTO OutrasReceitas);
        public ResponseDto DeletarOutrasReceitas(int codot);
        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitas();
        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitas(string dtinicial, string dtfinal);
        public ResponseDtoWithData<OutrasReceitasDTO> GetAllOutrasReceitasLegado(string dtinicial, string dtfinal);
    }
}
