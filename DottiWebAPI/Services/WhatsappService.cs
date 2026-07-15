namespace DottiWebAPI.Services
{
    using DottiWebAPI.DTOs;
    using System;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class WhatsappService
    {
        private readonly string? WhatsappBaseUrl = "http://localhost:8080";
        private readonly string? WhatsappApiKey = "";
        private readonly string? Endpoint = "";

        public class WhatsappMessageFileDto
        {
            [JsonPropertyName("number")]
            public string? Number { get; set; }

            [JsonPropertyName("mediatype")]
            public string? Mediatype { get; set; }

            [JsonPropertyName("mimetype")]
            public string? Mimetype { get; set; }

            [JsonPropertyName("caption")]
            public string? Caption { get; set; }

            [JsonPropertyName("media")]
            public string? Media { get; set; }

            [JsonPropertyName("fileName")]
            public string? FileName { get; set; }
        }

        public WhatsappService(IConfiguration configuration)
        {
            var whatsappParams = configuration.GetSection("WhatsParams");
            WhatsappBaseUrl = whatsappParams.GetValue<string>("WhatsappBaseUrl");
            WhatsappApiKey = whatsappParams.GetValue<string>("WhatsappApiKey");
            Endpoint = whatsappParams?.GetValue<string>("Endpoint");
        }

        public ResponseDto EnviarPdfWhatsapp(List<byte>? pdfBytes, string? numero, string? caption = null, string? fileName = null)
        {
            try
            {
                if (pdfBytes is null || pdfBytes.Count == 0)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = "PDF não foi gerado ou está vazio."
                    };
                }

                if (string.IsNullOrWhiteSpace(numero))
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = "Número do WhatsApp é obrigatório."
                    };
                }

                string mediaBase64 = Convert.ToBase64String(pdfBytes.ToArray());

                var payload = new WhatsappMessageFileDto
                {
                    Number = numero,
                    Mediatype = "document",
                    Mimetype = "application/pdf",
                    Caption = caption ?? "Documento PDF",
                    Media = $"{mediaBase64}",
                    FileName = string.IsNullOrWhiteSpace(fileName.Replace(" ","-")) ? "documento.pdf" : fileName
                };

                using var httpClient = new HttpClient
                {
                    BaseAddress = new Uri(WhatsappBaseUrl)
                };

                httpClient.DefaultRequestHeaders.Add("apikey", WhatsappApiKey);

                string json = JsonSerializer.Serialize(payload);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");

                using HttpResponseMessage response = httpClient.PostAsync(Endpoint, content).GetAwaiter().GetResult();
                string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if (!response.IsSuccessStatusCode)
                {
                    return new ResponseDto
                    {
                        IsOk = false,
                        Error = $"Erro API Whatsapp ({(int)response.StatusCode}): {responseBody}"
                    };
                }

                return new ResponseDto
                {
                    IsOk = true
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
