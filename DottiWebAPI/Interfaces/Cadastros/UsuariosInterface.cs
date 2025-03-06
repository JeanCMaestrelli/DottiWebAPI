using DottiWebAPI.DTOs;

namespace DottiWebAPI.Interfaces.Cadastros
{
    public interface UsuariosInterface
    {
        public ResponseDto CadastrarUsuarios(UsuarioDTO usuario);
        public ResponseDto AtualizarUsuarios(UsuarioDTO usuario);
        public ResponseDto DeletarUsuarios(string codusuario);
        public ResponseDtoWithData<UsuarioDTO> GetAllUsuarios();
    }
}
