using System.Text.Json.Serialization;
using PartyCheck.Users.Api.Models;
using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.DTOs.Responses;

/// <summary>
/// DTO de resposta com dados do usuário
/// </summary>
public class UserResponse
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter<UserProfile>))]
    public UserProfile Perfil { get; set; }
    
    public string NomePerfil { get; set; } = string.Empty;
    public string? IdEmpresa { get; set; }
    public string? NomeEmpresa { get; set; }
    public DateTime DataCadastro { get; set; }
    public DateTime? UltimoAcesso { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter<UserStatus>))]
    public UserStatus Status { get; set; }
    
    public static UserResponse FromEntity(Usuario usuario)
    {
        return new UserResponse
        {
            Id = usuario.IdUsuario,
            Nome = usuario.Nome,
            Cpf = usuario.Cpf,
            Email = usuario.Email,
            Telefone = usuario.Telefone,
            Perfil = (UserProfile)usuario.IdPerfil,
            NomePerfil = usuario.NomePerfil ?? GetDefaultProfileName(usuario.IdPerfil),
            IdEmpresa = usuario.IdEmpresa,
            NomeEmpresa = usuario.NomeEmpresa,
            DataCadastro = usuario.DthCadastro,
            UltimoAcesso = usuario.DthUltimoAcesso,
            Status = Enum.Parse<UserStatus>(usuario.Status)
        };
    }
    
    private static string GetDefaultProfileName(int idPerfil)
    {
        return idPerfil switch
        {
            1 => "Administrador",
            2 => "Administrador da Empresa",
            3 => "Dono da Festa",
            _ => "Desconhecido"
        };
    }
}

