using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.Infrastructure.Auth;

/// <summary>
/// Contexto do usuário autenticado
/// </summary>
public class UserContext
{
    /// <summary>
    /// ID do usuário no Cognito (sub)
    /// </summary>
    public string CognitoSub { get; set; } = string.Empty;
    
    /// <summary>
    /// ID do usuário no banco de dados
    /// </summary>
    public string? UserId { get; set; }
    
    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;
    
    /// <summary>
    /// Nome do usuário
    /// </summary>
    public string? Nome { get; set; }
    
    /// <summary>
    /// Perfil do usuário
    /// </summary>
    public UserProfile? Profile { get; set; }
    
    /// <summary>
    /// Grupos do Cognito
    /// </summary>
    public List<string> CognitoGroups { get; set; } = new();
    
    /// <summary>
    /// ID da empresa do usuário
    /// </summary>
    public string? EmpresaId { get; set; }
    
    /// <summary>
    /// Verifica se o usuário é admin do backoffice
    /// </summary>
    public bool IsBackofficeAdmin => CognitoGroups.Contains("backoffice_admin") || Profile == UserProfile.Admin;
    
    /// <summary>
    /// Verifica se o usuário é admin da empresa
    /// </summary>
    public bool IsCompanyAdmin => CognitoGroups.Contains("company_admin") || Profile == UserProfile.CompanyAdmin;
    
    /// <summary>
    /// Verifica se o usuário é dono de festa
    /// </summary>
    public bool IsPartyOwner => CognitoGroups.Contains("party_owner_admin") || Profile == UserProfile.PartyOwner;
    
    /// <summary>
    /// Verifica se o usuário pode acessar dados de uma empresa específica
    /// </summary>
    public bool CanAccessCompany(string? empresaId)
    {
        // Admin pode acessar qualquer empresa
        if (IsBackofficeAdmin)
            return true;
        
        // Sem empresa informada, nega acesso para não-admins
        if (string.IsNullOrEmpty(empresaId))
            return false;
        
        // Usuário deve pertencer à empresa
        return EmpresaId == empresaId;
    }
    
    /// <summary>
    /// Verifica se o usuário pode gerenciar outro usuário
    /// </summary>
    public bool CanManageUser(string? targetEmpresaId, UserProfile targetProfile)
    {
        // Admin pode gerenciar qualquer usuário
        if (IsBackofficeAdmin)
            return true;
        
        // CompanyAdmin pode gerenciar usuários da sua empresa (exceto outros admins)
        if (IsCompanyAdmin)
        {
            return CanAccessCompany(targetEmpresaId) && targetProfile != UserProfile.Admin;
        }
        
        // PartyOwner só pode gerenciar a si mesmo
        return false;
    }
}


