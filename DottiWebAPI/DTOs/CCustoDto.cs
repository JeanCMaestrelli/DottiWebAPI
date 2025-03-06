namespace DottiWebAPI.DTOs
{
    public class CCustoDto { 
        public string? CodColigada { get; set; }
        public string? CodcCusto { get; set; }
        public string? Nome { get; set; }
    }

    public class FilialCCustoDto
    {
        public string? CodColigada { get; set; }
        public string? CodcCusto { get; set; }
        public string? codfilial { get; set; }
    }
}
