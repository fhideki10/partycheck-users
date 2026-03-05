namespace PartyCheck.Users.Api.Models;

/// <summary>
/// Entidade que representa um perfil de usuário
/// </summary>
public class PerfilUsuario
{
    public int IdPerfil { get; set; }
    public string NomePerfil { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}

