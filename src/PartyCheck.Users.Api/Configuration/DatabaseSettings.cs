namespace PartyCheck.Users.Api.Configuration;

/// <summary>
/// Configurações de conexão com o banco de dados
/// </summary>
public class DatabaseSettings
{
    public const string SectionName = "Database";
    
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 3306;
    public string Database { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    /// <summary>
    /// Monta a connection string para MySQL
    /// </summary>
    public string GetConnectionString()
    {
        return $"Server={Host};Port={Port};Database={Database};User={Username};Password={Password};SslMode=Required;";
    }
}


