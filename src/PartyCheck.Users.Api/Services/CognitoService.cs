using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Microsoft.Extensions.Options;
using PartyCheck.Users.Api.Configuration;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.Services;

/// <summary>
/// Serviço de integração com AWS Cognito
/// </summary>
public class CognitoService : ICognitoService
{
    private readonly IAmazonCognitoIdentityProvider _cognitoClient;
    private readonly CognitoSettings _settings;
    private readonly ILogger<CognitoService> _logger;
    
    public CognitoService(
        IAmazonCognitoIdentityProvider cognitoClient,
        IOptions<CognitoSettings> settings,
        ILogger<CognitoService> logger)
    {
        _cognitoClient = cognitoClient;
        _settings = settings.Value;
        _logger = logger;
    }
    
    public async Task<string> CreateUserAsync(string email, string temporaryPassword, string nome)
    {
        try
        {
            var request = new AdminCreateUserRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email,
                MessageAction = MessageActionType.SUPPRESS, // Não envia email automático
                UserAttributes = new List<AttributeType>
                {
                    new() { Name = "email", Value = email },
                    new() { Name = "email_verified", Value = "false" },
                    new() { Name = "name", Value = nome }
                }
            };
            
            var response = await _cognitoClient.AdminCreateUserAsync(request);
            
            var cognitoSub = response.User.Attributes
                .FirstOrDefault(a => a.Name == "sub")?.Value 
                ?? throw new InvalidOperationException("Cognito Sub não retornado");
            
            // Define a senha como permanente (sem necessidade de troca)
            await _cognitoClient.AdminSetUserPasswordAsync(new AdminSetUserPasswordRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email,
                Password = temporaryPassword,
                Permanent = true
            });
            
            _logger.LogInformation("Usuário criado no Cognito: {Email}, Sub: {Sub}", email, cognitoSub);
            
            return cognitoSub;
        }
        catch (UsernameExistsException)
        {
            _logger.LogWarning("Usuário já existe no Cognito: {Email}", email);
            throw new InvalidOperationException($"O email {email} já está cadastrado no sistema");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao criar usuário no Cognito: {Email}", email);
            throw;
        }
    }
    
    public async Task AddUserToGroupAsync(string email, UserProfile profile)
    {
        var groupName = GetCognitoGroupName(profile);
        
        try
        {
            var request = new AdminAddUserToGroupRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email,
                GroupName = groupName
            };
            
            await _cognitoClient.AdminAddUserToGroupAsync(request);
            
            _logger.LogInformation("Usuário {Email} adicionado ao grupo {Group}", email, groupName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao adicionar usuário {Email} ao grupo {Group}", email, groupName);
            throw;
        }
    }
    
    public async Task RemoveUserFromGroupAsync(string email, UserProfile profile)
    {
        var groupName = GetCognitoGroupName(profile);
        
        try
        {
            var request = new AdminRemoveUserFromGroupRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email,
                GroupName = groupName
            };
            
            await _cognitoClient.AdminRemoveUserFromGroupAsync(request);
            
            _logger.LogInformation("Usuário {Email} removido do grupo {Group}", email, groupName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao remover usuário {Email} do grupo {Group}", email, groupName);
            throw;
        }
    }
    
    public async Task DisableUserAsync(string email)
    {
        try
        {
            var request = new AdminDisableUserRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email
            };
            
            await _cognitoClient.AdminDisableUserAsync(request);
            
            _logger.LogInformation("Usuário desabilitado no Cognito: {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao desabilitar usuário no Cognito: {Email}", email);
            throw;
        }
    }
    
    public async Task EnableUserAsync(string email)
    {
        try
        {
            var request = new AdminEnableUserRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email
            };
            
            await _cognitoClient.AdminEnableUserAsync(request);
            
            _logger.LogInformation("Usuário habilitado no Cognito: {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao habilitar usuário no Cognito: {Email}", email);
            throw;
        }
    }
    
    public async Task DeleteUserAsync(string email)
    {
        try
        {
            var request = new AdminDeleteUserRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email
            };
            
            await _cognitoClient.AdminDeleteUserAsync(request);
            
            _logger.LogInformation("Usuário deletado do Cognito: {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao deletar usuário do Cognito: {Email}", email);
            throw;
        }
    }
    
    public async Task UpdateUserAttributesAsync(string email, string? nome)
    {
        if (string.IsNullOrEmpty(nome))
            return;
        
        try
        {
            var request = new AdminUpdateUserAttributesRequest
            {
                UserPoolId = _settings.UserPoolId,
                Username = email,
                UserAttributes = new List<AttributeType>
                {
                    new() { Name = "name", Value = nome }
                }
            };
            
            await _cognitoClient.AdminUpdateUserAttributesAsync(request);
            
            _logger.LogInformation("Atributos do usuário atualizados no Cognito: {Email}", email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar atributos do usuário no Cognito: {Email}", email);
            throw;
        }
    }
    
    private string GetCognitoGroupName(UserProfile profile)
    {
        return profile switch
        {
            UserProfile.Admin => _settings.Groups.BackofficeAdmin,
            UserProfile.CompanyAdmin => _settings.Groups.CompanyAdmin,
            UserProfile.PartyOwner => _settings.Groups.PartyOwnerAdmin,
            _ => throw new ArgumentException($"Perfil não suportado: {profile}")
        };
    }
}


