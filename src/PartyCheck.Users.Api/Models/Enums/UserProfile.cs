namespace PartyCheck.Users.Api.Models.Enums;

/// <summary>
/// Perfis de usuário do sistema
/// </summary>
public enum UserProfile
{
    /// <summary>
    /// Administrador do backoffice - acesso completo ao sistema
    /// Grupo Cognito: backoffice_admin
    /// </summary>
    Admin = 1,
    
    /// <summary>
    /// Usuário do buffet - acesso à gestão de eventos da sua empresa
    /// Grupo Cognito: company_admin
    /// </summary>
    CompanyAdmin = 2,
    
    /// <summary>
    /// Dono da festa - acesso apenas ao seu evento
    /// Grupo Cognito: party_owner_admin
    /// </summary>
    PartyOwner = 3
}

