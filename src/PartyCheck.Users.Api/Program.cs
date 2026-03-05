using System.Text.Json;
using System.Text.Json.Serialization;
using Amazon.Lambda.AspNetCoreServer.Hosting;
using Amazon.Lambda.Serialization.SystemTextJson;
using PartyCheck.Users.Api;
using PartyCheck.Users.Api.Extensions;
using PartyCheck.Users.Api.Middleware;
using PartyCheck.Users.Api.Routes;

var builder = WebApplication.CreateBuilder(args);

// Detecta se está rodando localmente
var isLocal = builder.Environment.EnvironmentName.Equals("LOCAL", StringComparison.OrdinalIgnoreCase)
    || builder.Environment.EnvironmentName.Equals("Development", StringComparison.OrdinalIgnoreCase);

// JSON com source generation (AOT-compatible) — substitui AddControllers().AddJsonOptions()
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

// Adiciona configurações
builder.Services.AddAppConfiguration(builder.Configuration);

// Adiciona serviços
builder.Services.AddDatabase();
builder.Services.AddBusinessServices();
builder.Services.AddAwsServices(builder.Configuration);
builder.Services.AddUserContext();

// Adiciona autenticação
builder.Services.AddCognitoAuthentication(builder.Configuration);

// Swagger (apenas local)
if (isLocal)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new()
        {
            Title = "PartyCheck Users API",
            Version = "v1",
            Description = "API de gestão de usuários do sistema PartyCheck"
        });

        options.AddSecurityDefinition("Bearer", new()
        {
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Insira o token JWT do Cognito"
        });

        options.AddSecurityRequirement(new()
        {
            {
                new()
                {
                    Reference = new()
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
}

// Configura AWS Lambda
if (!isLocal)
{
    builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi, (HostingOptions options) =>
    {
        options.Serializer = new SourceGeneratorLambdaJsonSerializer<LambdaEventSerializerContext>();
    });
}

var app = builder.Build();

// Middleware de exceção global
app.UseGlobalExceptionHandler();

if (isLocal)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "PartyCheck Users API v1");
        options.RoutePrefix = string.Empty;
    });

    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseUserContext();

// Endpoints Minimal API
// Registra sob /api/v1 (local) e /v1 (Lambda — API Gateway strip o stage name do path)
var apiV1 = app.MapGroup("/api/v1");
HealthEndpoints.Map(apiV1.MapGroup("/health"));
UserEndpoints.Map(apiV1.MapGroup("/users").RequireAuthorization());

var v1 = app.MapGroup("/v1");
HealthEndpoints.Map(v1.MapGroup("/health"));
UserEndpoints.Map(v1.MapGroup("/users").RequireAuthorization());

if (isLocal)
{
    Console.WriteLine("===========================================");
    Console.WriteLine("  PartyCheck Users API - Modo Local");
    Console.WriteLine("===========================================");
    Console.WriteLine($"  Ambiente: {builder.Environment.EnvironmentName}");
    Console.WriteLine("  Swagger: http://localhost:5000");
    Console.WriteLine("===========================================");

    app.Run("http://localhost:5000");
}
else
{
    app.Run();
}
