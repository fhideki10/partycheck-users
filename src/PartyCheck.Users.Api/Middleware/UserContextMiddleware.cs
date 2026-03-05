using System.Security.Claims;
using PartyCheck.Users.Api.Infrastructure.Auth;
using PartyCheck.Users.Api.Models.Enums;
using PartyCheck.Users.Api.Repositories;

namespace PartyCheck.Users.Api.Middleware;

/// <summary>
/// Middleware para popular o contexto do usuário autenticado
/// </summary>
public class UserContextMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UserContextMiddleware> _logger;
    
    public UserContextMiddleware(RequestDelegate next, ILogger<UserContextMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(
        HttpContext context, 
        IUserContextAccessor userContextAccessor,
        IUserRepository userRepository)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            try
            {
                var userContext = await BuildUserContextAsync(context.User, userRepository);
                userContextAccessor.SetUserContext(userContext);
                
                _logger.LogDebug(
                    "UserContext populado: Sub={Sub}, UserId={UserId}, Profile={Profile}, Empresa={Empresa}",
                    userContext.CognitoSub,
                    userContext.UserId,
                    userContext.Profile,
                    userContext.EmpresaId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao popular UserContext");
            }
        }
        
        await _next(context);
    }
    
    private async Task<UserContext> BuildUserContextAsync(ClaimsPrincipal principal, IUserRepository userRepository)
    {
        var userContext = new UserContext();
        
        // Obtém claims do token JWT (Cognito)
        userContext.CognitoSub = principal.FindFirstValue("sub") 
            ?? principal.FindFirstValue(ClaimTypes.NameIdentifier) 
            ?? string.Empty;
        
        userContext.Email = principal.FindFirstValue("email") 
            ?? principal.FindFirstValue(ClaimTypes.Email) 
            ?? string.Empty;
        
        userContext.Nome = principal.FindFirstValue("name") 
            ?? principal.FindFirstValue(ClaimTypes.Name);
        
        // Obtém grupos do Cognito
        // O Cognito envia os grupos no claim "cognito:groups"
        var groupsClaim = principal.FindAll("cognito:groups")
            .Select(c => c.Value)
            .ToList();
        
        userContext.CognitoGroups = groupsClaim;
        
        // Busca dados adicionais do banco
        if (!string.IsNullOrEmpty(userContext.CognitoSub))
        {
            var usuario = await userRepository.GetByCognitoSubAsync(userContext.CognitoSub);
            
            if (usuario != null)
            {
                userContext.UserId = usuario.IdUsuario;
                userContext.Profile = (UserProfile)usuario.IdPerfil;
                userContext.EmpresaId = usuario.IdEmpresa;
                userContext.Nome = usuario.Nome;
            }
        }
        
        return userContext;
    }
}

/// <summary>
/// Extension methods para registrar o middleware
/// </summary>
public static class UserContextMiddlewareExtensions
{
    public static IApplicationBuilder UseUserContext(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<UserContextMiddleware>();
    }
}


