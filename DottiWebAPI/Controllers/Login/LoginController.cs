using Microsoft.AspNetCore.Mvc;
using DottiWebAPI.DTOs;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Service;

namespace DottiWebAPI.Controllers
{
    [ApiController]
    [Route("DottiWebAPI")]
    public class LoginController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly LoginInterface _Login;
        public LoginController(TokenService tokenService, LoginInterface loginInterface)
        {
            _tokenService = tokenService;
            _Login = loginInterface;
        }

        [HttpPost]
        [Route("login")]
        public ActionResult<UsuarioDTO> AuthenticateAsync([FromBody] LoginDTO Login)
        {

            if (Login.USUARIO == null || Login.SENHA == null) 
            {
                return BadRequest(new { Message = "Verifique usuario e senha." });
            }

            var login = _Login.Logar(Login.USUARIO, Login.SENHA);

            if (login.IsOk)
            {
                var token = _tokenService.GerarToken(login.Data[0]);
                if (token.IsOk == false)
                {
                    return BadRequest(new { Message = "Foram encontrados erros na requisição POST.", Exception = token.Error });
                }
                else
                {
                    return Ok(new { token = token.Data[0].ToString(), usuario = login.Data[0] });
                }
            }
            else
            {
                return BadRequest(new { Message = login.Error });
            }

        }

        [HttpGet]
        [Route("GetToken")]
        public ActionResult GetToken(string USUARIO, string SENHA)
        {

            if (USUARIO == null || SENHA == null)
            {
                return BadRequest(new { Message = "Verifique usuario e senha." });
            }

            var login = _Login.Logar(USUARIO, SENHA);

            if (login.IsOk)
            {
                var token = _tokenService.GerarToken(login.Data[0]);
                if (token.IsOk == false)
                {
                    return BadRequest(new { Message = "Foram encontrados erros na requisição POST.", Exception = token.Error });
                }
                else
                {
                    return Ok(new { token = token.Data[0].ToString()});
                }
            }
            else
            {
                return BadRequest(new { Message = login.Error });
            }

        }
    }
}
