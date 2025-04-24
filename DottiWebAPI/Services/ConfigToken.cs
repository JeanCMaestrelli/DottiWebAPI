using System.Diagnostics;
using System.Text;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using static System.Net.Mime.MediaTypeNames;

namespace DottiWebAPI.Service
{
    public class ConfigToken
    {
        private readonly IConfiguration _config;
        public ConfigToken(IConfiguration config)
        {
            _config = config;
        }
        public string GetSecret()
        {
            string? Secret = _config.GetSection("ConfigToken").GetSection("Secret").Value;
            return Secret == null ? "" : Secret;
        }
    }
}
