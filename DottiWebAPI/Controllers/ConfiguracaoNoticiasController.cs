using System.Security.Claims;
using Dapper;
using DottiWebAPI.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DottiWebAPI.Controllers;

[ApiController]
[Route("DottiWebAPI/noticias/configuracao")]
[Authorize]
public class ConfiguracaoNoticiasController : ControllerBase
{
    private readonly DapperContext _context;
    private static readonly HashSet<string> CategoriasPermitidas = new(StringComparer.Ordinal)
        { "general", "business", "politics", "tech", "science", "health", "sports", "entertainment", "food", "travel" };

    public ConfiguracaoNoticiasController(DapperContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Obter()
    {
        var usuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(usuario)) return Unauthorized(new { message = "Entre novamente para configurar as notícias." });
        using var connection = _context.CreateConnection();
        var config = await connection.QuerySingleOrDefaultAsync<ConfiguracaoNoticiasDto>(
            "SELECT Exibir, Categorias FROM ConfiguracaoNoticias WHERE CodUsuario = @Usuario", new { Usuario = usuario });
        return Ok(config ?? new ConfiguracaoNoticiasDto());
    }

    [HttpPost]
    public async Task<IActionResult> Salvar([FromBody] ConfiguracaoNoticiasDto config)
    {
        var usuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(usuario)) return Unauthorized(new { message = "Entre novamente para configurar as notícias." });
        var categorias = (config.Categorias ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct().ToArray();
        if (categorias.Length == 0 || categorias.Any(c => !CategoriasPermitidas.Contains(c)))
            return BadRequest(new { message = "Selecione ao menos uma categoria válida." });
        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(@"UPDATE ConfiguracaoNoticias SET Exibir = @Exibir, Categorias = @Categorias WHERE CodUsuario = @Usuario;
            IF @@ROWCOUNT = 0 INSERT INTO ConfiguracaoNoticias (CodUsuario, Exibir, Categorias) VALUES (@Usuario, @Exibir, @Categorias);",
            new { Usuario = usuario, config.Exibir, Categorias = string.Join(',', categorias) });
        return Ok(new { config.Exibir, Categorias = string.Join(',', categorias) });
    }
}

public class ConfiguracaoNoticiasDto
{
    public bool Exibir { get; set; } = true;
    public string Categorias { get; set; } = "business,politics,general";
}
