using System.Data;
using Microsoft.Extensions.Options;
using MySqlConnector;
using PartyCheck.Users.Api.Configuration;

namespace PartyCheck.Users.Api.Infrastructure.Database;

/// <summary>
/// Factory para criação de conexões MySQL
/// </summary>
public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly DatabaseSettings _settings;
    
    public MySqlConnectionFactory(IOptions<DatabaseSettings> settings)
    {
        _settings = settings.Value;
    }
    
    public IDbConnection CreateConnection()
    {
        return new MySqlConnection(_settings.GetConnectionString());
    }
}

