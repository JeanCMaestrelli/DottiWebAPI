using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Login
{
    public interface LoginInterface
    {
        public ResponseDtoWithData<UsuarioDTO> Logar(string USUARIO, string SENHA);
    }
}
