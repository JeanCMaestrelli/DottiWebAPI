using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface CdeparaInterface
    {
        public ResponseDto CadastrarCdepara(CdeparaDTO Cdepara);
        public ResponseDto AtualizarCdepara(CdeparaDTO Cdepara);
        public ResponseDto DeletarCdepara(int codcdepara);
        public ResponseDtoWithData<CdeparaDTO> GetAllCdepara();
        public ResponseDto SincronizarContas();
    }
}
