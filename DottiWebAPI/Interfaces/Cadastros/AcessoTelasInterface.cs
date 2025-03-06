using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface AcessoTelasInterface
    {
        public ResponseDto UpdatePermissoesTelas(List<TelasDTO> telas);
    }
}
