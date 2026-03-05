using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.Services;

/// <summary>
/// Interface do serviço de integração com AWS Cognito
/// </summary>
public interface ICognitoService
{
    /// <summary>
    /// Cria um novo usuário no Cognito
    /// </summary>
    /// <param name="email">Email do usuário</param>
    /// <param name="temporaryPassword">Senha temporária</param>
    /// <param name="nome">Nome do usuário</param>
    /// <returns>Cognito Sub (ID do usuário no Cognito)</returns>
    Task<string> CreateUserAsync(string email, string temporaryPassword, string nome);
    
    /// <summary>
    /// Adiciona o usuário a um grupo do Cognito
    /// </summary>
    /// <param name="email">Email do usuário</param>
    /// <param name="profile">Perfil do usuário para mapear ao grupo</param>
    Task AddUserToGroupAsync(string email, UserProfile profile);
    
    /// <summary>
    /// Remove o usuário de um grupo do Cognito
    /// </summary>
    Task RemoveUserFromGroupAsync(string email, UserProfile profile);
    
    /// <summary>
    /// Desabilita um usuário no Cognito
    /// </summary>
    Task DisableUserAsync(string email);
    
    /// <summary>
    /// Habilita um usuário no Cognito
    /// </summary>
    Task EnableUserAsync(string email);
    
    /// <summary>
    /// Deleta um usuário do Cognito
    /// </summary>
    Task DeleteUserAsync(string email);
    
    /// <summary>
    /// Atualiza atributos do usuário no Cognito
    /// </summary>
    Task UpdateUserAttributesAsync(string email, string? nome);
}


