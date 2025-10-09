namespace DottiWebAPI.DTOs
{
    public class LSTEMAIL
    {
        public string? IDMAPA { get; set; }
        public string? IDSOCIO { get; set; }
        public string? EMAIL { get; set; }
        public string? RELATORIO { get; set; }
    }

    public class ParamsEmail
    {
        public string? SmtpServer { get; set; }
        public int SmtpPort { get; set; }
        public string? SmtpUser { get; set; }
        public string? SmtpPass { get; set; }
        public string? Sender { get; set; }
        public string? Autor { get; set; }
    }
}
