using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.DTOs.Responses;

namespace PartyCheck.Users.Api.Services;

/// <summary>
/// Interface do serviço de usuários
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Cria um novo usuário
    /// </summary>
    Task<UserResponse> CreateAsync(CreateUserRequest request);
    
    /// <summary>
    /// Obtém um usuário pelo ID
    /// </summary>
    Task<UserResponse?> GetByIdAsync(string id);
    
    /// <summary>
    /// Obtém dados do usuário autenticado
    /// </summary>
    Task<UserResponse?> GetCurrentUserAsync();
    
    /// <summary>
    /// Lista usuários com filtros
    /// </summary>
    Task<PagedResponse<UserResponse>> GetAllAsync(UserFilterRequest filter);
    
    /// <summary>
    /// Atualiza um usuário
    /// </summary>
    Task<UserResponse?> UpdateAsync(string id, UpdateUserRequest request);
}


