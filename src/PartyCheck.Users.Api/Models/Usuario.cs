using PartyCheck.Users.Api.Models.Enums;

namespace PartyCheck.Users.Api.Models;

/// <summary>
/// Entidade que representa um usuário no sistema
/// </summary>
public class Usuario
{
    public string IdUsuario { get; set; } = string.Empty;
    public string CognitoSub { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public int IdPerfil { get; set; }
    public string? IdEmpresa { get; set; }
    public DateTime DthCadastro { get; set; }
    public DateTime? DthUltimoAcesso { get; set; }
    public string Status { get; set; } = "ATIVO";
    
    // Propriedades de navegação (para joins)
    public string? NomePerfil { get; set; }
    public string? NomeEmpresa { get; set; }
}

