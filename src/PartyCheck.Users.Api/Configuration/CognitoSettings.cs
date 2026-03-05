namespace PartyCheck.Users.Api.Configuration;

/// <summary>
/// Configurações do AWS Cognito
/// </summary>
public class CognitoSettings
{
    public const string SectionName = "Cognito";
    
    public string UserPoolId { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string Region { get; set; } = "us-east-1";
    
    /// <summary>
    /// Access Key para ambiente local (não usar em produção)
    /// </summary>
    public string? AccessKey { get; set; }
    
    /// <summary>
    /// Secret Key para ambiente local (não usar em produção)
    /// </summary>
    public string? SecretKey { get; set; }
    
    /// <summary>
    /// Grupos do Cognito mapeados para os perfis
    /// </summary>
    public CognitoGroups Groups { get; set; } = new();
}

public class CognitoGroups
{
    public string BackofficeAdmin { get; set; } = "backoffice_admin";
    public string CompanyAdmin { get; set; } = "company_admin";
    public string PartyOwnerAdmin { get; set; } = "party_owner_admin";
}


