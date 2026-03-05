using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.DTOs.Requests;

/// <summary>
/// DTO para criação de um novo usuário
/// </summary>
public class CreateUserRequest
{
    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
    public string Nome { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O CPF é obrigatório")]
    [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve ter 11 dígitos")]
    [RegularExpression(@"^\d{11}$", ErrorMessage = "O CPF deve conter apenas números")]
    public string Cpf { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email inválido")]
    [StringLength(100, ErrorMessage = "O email deve ter no máximo 100 caracteres")]
    public string Email { get; set; } = string.Empty;
    
    [Phone(ErrorMessage = "Telefone inválido")]
    [StringLength(15, ErrorMessage = "O telefone deve ter no máximo 15 caracteres")]
    public string? Telefone { get; set; }
    
    [Required(ErrorMessage = "O perfil é obrigatório")]
    [JsonConverter(typeof(JsonStringEnumConverter<UserProfile>))]
    public UserProfile Perfil { get; set; }
    
    /// <summary>
    /// ID da empresa (obrigatório para CompanyAdmin e PartyOwner)
    /// </summary>
    public string? IdEmpresa { get; set; }
    
    /// <summary>
    /// Senha para o usuário no Cognito
    /// </summary>
    [Required(ErrorMessage = "A senha é obrigatória")]
    [StringLength(50, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 e 50 caracteres")]
    public string Senha { get; set; } = string.Empty;
}

