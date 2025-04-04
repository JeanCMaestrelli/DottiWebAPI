namespace DottiWebAPI.DTOs
{
    public class UsuarioDTO
    {
        public string? CODUSUARIOS { get; set; }
        public string? CODPERFIL { get; set; }
        public string? PERFIL { get; set; }
        public string? NOME { get; set; }
        public string? LOGIN { get; set; }
        public string? SENHA { get; set; }
        public string? ATIVO { get; set; }
        public int CODUSUARIOCAD { get; set; }
        public string? DTCRIACAO { get; set; }
        public int CODUSUARIOALT { get; set; }
        public string? DTALTERACAO { get; set; }
        public PerfilAcessoDTO? PERFILACESSO { get; set; }
    }
}
