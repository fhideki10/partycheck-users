using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.Runtime;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PartyCheck.Users.Api.Configuration;
using PartyCheck.Users.Api.Infrastructure.Auth;
using PartyCheck.Users.Api.Infrastructure.Database;
using PartyCheck.Users.Api.Repositories;
using PartyCheck.Users.Api.Services;

namespace PartyCheck.Users.Api.Extensions;

/// <summary>
/// Extensões para configuração de serviços
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adiciona configurações do appsettings
    /// </summary>
    public static IServiceCollection AddAppConfiguration(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.Configure<DatabaseSettings>(configuration.GetSection(DatabaseSettings.SectionName));
        services.Configure<CognitoSettings>(configuration.GetSection(CognitoSettings.SectionName));
        
        return services;
    }
    
    /// <summary>
    /// Adiciona serviços de banco de dados
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, MySqlConnectionFactory>();
        services.AddScoped<IUserRepository, UserRepository>();
        
        return services;
    }
    
    /// <summary>
    /// Adiciona serviços de negócio
    /// </summary>
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        
        return services;
    }
    
    /// <summary>
    /// Adiciona serviços AWS
    /// </summary>
    public static IServiceCollection AddAwsServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var cognitoSettings = configuration.GetSection(CognitoSettings.SectionName).Get<CognitoSettings>();
        var region = RegionEndpoint.GetBySystemName(cognitoSettings?.Region ?? "us-east-1");
        
        services.AddSingleton<IAmazonCognitoIdentityProvider>(_ =>
        {
            // Ambiente local: usa credenciais explícitas se configuradas
            if (!string.IsNullOrEmpty(cognitoSettings?.AccessKey) && 
                !string.IsNullOrEmpty(cognitoSettings?.SecretKey))
            {
                var credentials = new BasicAWSCredentials(
                    cognitoSettings.AccessKey, 
                    cognitoSettings.SecretKey);
                
                return new AmazonCognitoIdentityProviderClient(credentials, region);
            }
            
            // Lambda/produção: usa IAM role da instância
            return new AmazonCognitoIdentityProviderClient(region);
        });
        
        services.AddScoped<ICognitoService, CognitoService>();
        
        return services;
    }
    
    /// <summary>
    /// Adiciona contexto do usuário
    /// </summary>
    public static IServiceCollection AddUserContext(this IServiceCollection services)
    {
        services.AddSingleton<IUserContextAccessor, UserContextAccessor>();
        
        return services;
    }
    
    /// <summary>
    /// Adiciona autenticação JWT com Cognito
    /// </summary>
    public static IServiceCollection AddCognitoAuthentication(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var cognitoSettings = configuration.GetSection(CognitoSettings.SectionName).Get<CognitoSettings>();
        
        if (cognitoSettings == null)
        {
            throw new InvalidOperationException("Configurações do Cognito não encontradas");
        }
        
        var authority = $"https://cognito-idp.{cognitoSettings.Region}.amazonaws.com/{cognitoSettings.UserPoolId}";
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = authority,
                    ValidateAudience = false, // Cognito não envia audience no token
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true
                };
                
                // Mapeia claims do Cognito
                options.MapInboundClaims = false;
                /*
                // Eventos para troubleshooting de autenticação
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearerAuth");
                        
                        logger.LogError(context.Exception, 
                            "[AUTH FAILED] Tipo: {ExceptionType}, Mensagem: {Message}", 
                            context.Exception.GetType().Name, 
                            context.Exception.Message);
                        
                        if (context.Exception.InnerException != null)
                        {
                            logger.LogError("[AUTH FAILED] InnerException: {Inner}", 
                                context.Exception.InnerException.Message);
                        }
                        
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearerAuth");
                        
                        var claims = context.Principal?.Claims
                            .Select(c => $"{c.Type}={c.Value}");
                        
                        logger.LogInformation("[AUTH OK] Token validado. Claims: {Claims}", 
                            string.Join(", ", claims ?? Array.Empty<string>()));
                        
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearerAuth");
                        
                        logger.LogWarning(
                            "[AUTH CHALLENGE] Error: {Error}, ErrorDescription: {ErrorDescription}, AuthHeader presente: {HasAuth}",
                            context.Error,
                            context.ErrorDescription,
                            context.Request.Headers.ContainsKey("Authorization"));
                        
                        return Task.CompletedTask;
                    },
                    OnMessageReceived = context =>
                    {
                        var logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("JwtBearerAuth");
                        
                        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
                        logger.LogDebug("[AUTH RECEIVED] Authorization header: {Header}", 
                            authHeader != null 
                                ? $"{authHeader[..Math.Min(40, authHeader.Length)]}..." 
                                : "(ausente)");
                        
                        return Task.CompletedTask;
                    }
                };*/
            });
        
        services.AddAuthorization();
        
        return services;
    }
}

