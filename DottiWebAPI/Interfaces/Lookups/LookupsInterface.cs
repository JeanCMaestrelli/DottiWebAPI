using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Lookups
{
    public interface LookupsInterface
    {
        public ResponseDto GetPermissoesTelas(string codperfil, string tela, string tipoacesso);
        public ResponseDtoWithData<TelasDTO> GetAllPermissoes(string codperfil);
        public ResponseDtoWithData<PerfilAcessoDTO> GetAllPerfilAcesso();
    }
}
