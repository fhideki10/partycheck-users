using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.DTOs.Requests;

/// <summary>
/// DTO para atualização de um usuário existente
/// </summary>
public class UpdateUserRequest
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string? Nome { get; set; }
    
    [Phone(ErrorMessage = "Telefone inválido")]
    [StringLength(15, ErrorMessage = "O telefone deve ter no máximo 15 caracteres")]
    public string? Telefone { get; set; }
    
    /// <summary>
    /// ID da empresa (pode ser alterado apenas por Admin)
    /// </summary>
    public string? IdEmpresa { get; set; }
    
    /// <summary>
    /// Status do usuário (pode ser alterado apenas por Admin ou CompanyAdmin)
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<UserStatus>))]
    public UserStatus? Status { get; set; }
}

