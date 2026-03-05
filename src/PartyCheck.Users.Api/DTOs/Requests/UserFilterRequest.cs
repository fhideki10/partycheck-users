using System.Text.Json.Serialization;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.DTOs.Requests;

/// <summary>
/// DTO para filtros de listagem de usuários
/// </summary>
public class UserFilterRequest
{
    /// <summary>
    /// Filtrar por ID da empresa
    /// </summary>
    public string? IdEmpresa { get; set; }
    
    /// <summary>
    /// Filtrar por CPF (busca exata)
    /// </summary>
    public string? Cpf { get; set; }
    
    /// <summary>
    /// Filtrar por email (busca parcial)
    /// </summary>
    public string? Email { get; set; }
    
    /// <summary>
    /// Filtrar por nome (busca parcial)
    /// </summary>
    public string? Nome { get; set; }
    
    /// <summary>
    /// Filtrar por perfil
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<UserProfile>))]
    public UserProfile? Perfil { get; set; }
    
    /// <summary>
    /// Filtrar por status
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<UserStatus>))]
    public UserStatus? Status { get; set; }
    
    /// <summary>
    /// Número da página (começa em 1)
    /// </summary>
    public int Pagina { get; set; } = 1;
    
    /// <summary>
    /// Quantidade de registros por página
    /// </summary>
    public int TamanhoPagina { get; set; } = 20;
}

