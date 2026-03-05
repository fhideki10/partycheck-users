using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.Models;

namespace PartyCheck.Users.Api.Repositories;

/// <summary>
/// Interface do repositório de usuários
/// </summary>
public interface IUserRepository
{
    /// <summary>
    /// Obtém um usuário pelo ID
    /// </summary>
    Task<Usuario?> GetByIdAsync(string id);
    
    /// <summary>
    /// Obtém um usuário pelo Cognito Sub
    /// </summary>
    Task<Usuario?> GetByCognitoSubAsync(string cognitoSub);
    
    /// <summary>
    /// Obtém um usuário pelo CPF
    /// </summary>
    Task<Usuario?> GetByCpfAsync(string cpf);
    
    /// <summary>
    /// Obtém um usuário pelo email
    /// </summary>
    Task<Usuario?> GetByEmailAsync(string email);
    
    /// <summary>
    /// Lista usuários com filtros e paginação
    /// </summary>
    Task<(IEnumerable<Usuario> Usuarios, int Total)> GetAllAsync(UserFilterRequest filter, string? empresaIdRestricao = null);
    
    /// <summary>
    /// Cria um novo usuário
    /// </summary>
    Task<string> CreateAsync(Usuario usuario);
    
    /// <summary>
    /// Atualiza um usuário existente
    /// </summary>
    Task<bool> UpdateAsync(Usuario usuario);
    
    /// <summary>
    /// Atualiza a data do último acesso
    /// </summary>
    Task UpdateLastAccessAsync(string id);
    
    /// <summary>
    /// Verifica se um CPF já existe
    /// </summary>
    Task<bool> CpfExistsAsync(string cpf);
    
    /// <summary>
    /// Verifica se um email já existe
    /// </summary>
    Task<bool> EmailExistsAsync(string email);
}


