namespace PartyCheck.Users.Api.Infrastructure.Auth;

/// <summary>
/// Interface para acesso ao contexto do usuário autenticado
/// </summary>
public interface IUserContextAccessor
{
    /// <summary>
    /// Obtém o contexto do usuário atual
    /// </summary>
    UserContext? UserContext { get; }
    
    /// <summary>
    /// Define o contexto do usuário
    /// </summary>
    void SetUserContext(UserContext context);
}

/// <summary>
/// Implementação do accessor do contexto do usuário
/// </summary>
public class UserContextAccessor : IUserContextAccessor
{
    private readonly AsyncLocal<UserContext?> _userContext = new();
    
    public UserContext? UserContext => _userContext.Value;
    
    public void SetUserContext(UserContext context)
    {
        _userContext.Value = context;
    }
}


