using System.Data;

namespace PartyCheck.Users.Api.Infrastructure.Database;

/// <summary>
/// Factory para criação de conexões com o banco de dados
/// </summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}


