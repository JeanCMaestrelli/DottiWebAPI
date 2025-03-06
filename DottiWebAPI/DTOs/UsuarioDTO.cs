namespace DottiWebAPI.DTOs
{
    public class UsuarioDTO
    {
        public string? CODUSUARIOS { get; set; }
        public string? CODPERFIL { get; set; }
        public string? PERFIL { get; set; }
        public string? NOME { get; set; }
        public string? WHATS { get; set; }
        public string? EMAIL { get; set; }
        public string? LOGIN { get; set; }
        public string? SENHA { get; set; }
        public string? APROVADOR { get; set; }
        public string? ATIVO { get; set; }
        public string? ESTADOSAP { get; set; }
        public string? DTCRIACAO { get; set; }
        public string? DTALTERACAO { get; set; }
        public string? IDPESSOA { get; set; }
        public PerfilAcessoDTO? PERFILACESSO { get; set; }
    }
}
