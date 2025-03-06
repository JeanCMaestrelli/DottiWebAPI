
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using DottiWebAPI.Context;
using DottiWebAPI.Interfaces.Login;
using DottiWebAPI.Repository.Login;
using DottiWebAPI.Service;
using DottiWebAPI.Interfaces.Cadastros;
using DottiWebAPI.Interfaces.Lookups;
using DottiWebAPI.Repository.Cadastros;
using DottiWebAPI.Repository.Lookups;

var builder = WebApplication.CreateBuilder(args);

//##################### CONFIG JWT #####################
var config = new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false)
        .Build();
string? Secret = config.GetSection("ConfigToken").GetSection("Secret").Value;
var key = Encoding.ASCII.GetBytes(Secret);
builder.Services.AddAuthentication(configureOptions: x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});
//######################################################

builder.Services.AddSingleton<ConfigToken>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<LookupsInterface, LookupsRepository>();
builder.Services.AddScoped<LoginInterface, LoginRepositoty>();
builder.Services.AddScoped<UsuariosInterface, UsuariosRepository>();
builder.Services.AddScoped<AcessoTelasInterface, AcessoTelasRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "DottiWebAPI", Version = "v1" });

    //var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    //var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    //c.IncludeXmlComments(xmlPath);


    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
    {
        Description = "JWT Authorization Header - utilizado com Bearer Authentication.\r\n\r\n" +
                       "Digite seu token no campo abaixo.\r\n\r\n" +
                       "Exemplo (informar sem as aspas):  \" Bearer REDACTED_TOKEN\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[]{}
        }

    });
});

var Allow = "Cors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: Allow,
    builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseCors(Allow);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(op => op.SwaggerEndpoint("/swagger/v1/swagger.json", "DottiWebAPI"));
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(op => op.SwaggerEndpoint("/swagger/v1/swagger.json", "DottiWebAPI"));
}

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
