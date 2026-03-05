using Dapper;
using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.Infrastructure.Database;
using PartyCheck.Users.Api.Models;

namespace PartyCheck.Users.Api.Repositories;

/// <summary>
/// Repositório de usuários usando Dapper (compatível com AOT)
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly ILogger<UserRepository> _logger;
    
    public UserRepository(IDbConnectionFactory connectionFactory, ILogger<UserRepository> logger)
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }
    
    public async Task<Usuario?> GetByIdAsync(string id)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT 
                u.ID_USUARIO as IdUsuario, u.COGNITO_SUB as CognitoSub, u.NOME as Nome,
                u.CPF as Cpf, u.EMAIL as Email, u.TELEFONE as Telefone,
                u.ID_PERFIL as IdPerfil, u.ID_EMPRESA as IdEmpresa,
                u.DTH_CADASTRO as DthCadastro, u.DTH_ULTIMO_ACESSO as DthUltimoAcesso,
                u.STATUS as Status, p.NOME_PERFIL as NomePerfil, e.NOME_FANTASIA as NomeEmpresa
            FROM TB_USUARIO u
            INNER JOIN TB_PERFIL_USUARIO p ON u.ID_PERFIL = p.ID_PERFIL
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            WHERE u.ID_USUARIO = @Id";
        
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Id = id });
    }
    
    public async Task<Usuario?> GetByCognitoSubAsync(string cognitoSub)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT 
                u.ID_USUARIO as IdUsuario, u.COGNITO_SUB as CognitoSub, u.NOME as Nome,
                u.CPF as Cpf, u.EMAIL as Email, u.TELEFONE as Telefone,
                u.ID_PERFIL as IdPerfil, u.ID_EMPRESA as IdEmpresa,
                u.DTH_CADASTRO as DthCadastro, u.DTH_ULTIMO_ACESSO as DthUltimoAcesso,
                u.STATUS as Status, p.NOME_PERFIL as NomePerfil, e.NOME_FANTASIA as NomeEmpresa
            FROM TB_USUARIO u
            INNER JOIN TB_PERFIL_USUARIO p ON u.ID_PERFIL = p.ID_PERFIL
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            WHERE u.COGNITO_SUB = @CognitoSub";
        
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { CognitoSub = cognitoSub });
    }
    
    public async Task<Usuario?> GetByCpfAsync(string cpf)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT 
                u.ID_USUARIO as IdUsuario, u.COGNITO_SUB as CognitoSub, u.NOME as Nome,
                u.CPF as Cpf, u.EMAIL as Email, u.TELEFONE as Telefone,
                u.ID_PERFIL as IdPerfil, u.ID_EMPRESA as IdEmpresa,
                u.DTH_CADASTRO as DthCadastro, u.DTH_ULTIMO_ACESSO as DthUltimoAcesso,
                u.STATUS as Status, p.NOME_PERFIL as NomePerfil, e.NOME_FANTASIA as NomeEmpresa
            FROM TB_USUARIO u
            INNER JOIN TB_PERFIL_USUARIO p ON u.ID_PERFIL = p.ID_PERFIL
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            WHERE u.CPF = @Cpf";
        
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Cpf = cpf });
    }
    
    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            SELECT 
                u.ID_USUARIO as IdUsuario, u.COGNITO_SUB as CognitoSub, u.NOME as Nome,
                u.CPF as Cpf, u.EMAIL as Email, u.TELEFONE as Telefone,
                u.ID_PERFIL as IdPerfil, u.ID_EMPRESA as IdEmpresa,
                u.DTH_CADASTRO as DthCadastro, u.DTH_ULTIMO_ACESSO as DthUltimoAcesso,
                u.STATUS as Status, p.NOME_PERFIL as NomePerfil, e.NOME_FANTASIA as NomeEmpresa
            FROM TB_USUARIO u
            INNER JOIN TB_PERFIL_USUARIO p ON u.ID_PERFIL = p.ID_PERFIL
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            WHERE u.EMAIL = @Email";
        
        return await connection.QueryFirstOrDefaultAsync<Usuario>(sql, new { Email = email });
    }
    
    public async Task<(IEnumerable<Usuario> Usuarios, int Total)> GetAllAsync(UserFilterRequest filter, string? empresaIdRestricao = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        // Build WHERE clause based on filters
        var whereClauses = new List<string>();
        
        if (!string.IsNullOrEmpty(empresaIdRestricao))
            whereClauses.Add("u.ID_EMPRESA = @EmpresaIdRestricao");
        
        if (!string.IsNullOrEmpty(filter.IdEmpresa))
            whereClauses.Add("u.ID_EMPRESA = @IdEmpresa");
        
        if (!string.IsNullOrEmpty(filter.Cpf))
            whereClauses.Add("u.CPF = @Cpf");
        
        if (!string.IsNullOrEmpty(filter.Email))
            whereClauses.Add("u.EMAIL LIKE CONCAT('%', @Email, '%')");
        
        if (!string.IsNullOrEmpty(filter.Nome))
            whereClauses.Add("u.NOME LIKE CONCAT('%', @Nome, '%')");
        
        if (filter.Perfil.HasValue)
            whereClauses.Add("u.ID_PERFIL = @IdPerfil");
        
        if (filter.Status.HasValue)
            whereClauses.Add("u.STATUS = @Status");
        
        var whereClause = whereClauses.Count > 0 
            ? "WHERE " + string.Join(" AND ", whereClauses)
            : "";
        
        // Count query
        var countSql = $@"
            SELECT COUNT(*) 
            FROM TB_USUARIO u 
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            {whereClause}";
        
        var countParams = new
        {
            EmpresaIdRestricao = empresaIdRestricao,
            IdEmpresa = filter.IdEmpresa,
            Cpf = filter.Cpf,
            Email = filter.Email,
            Nome = filter.Nome,
            IdPerfil = filter.Perfil.HasValue ? (int)filter.Perfil.Value : 0,
            Status = filter.Status?.ToString()
        };
        
        var total = await connection.ExecuteScalarAsync<int>(countSql, countParams);
        
        // Select query with pagination
        var offset = (filter.Pagina - 1) * filter.TamanhoPagina;
        
        var sql = $@"
            SELECT 
                u.ID_USUARIO as IdUsuario, u.COGNITO_SUB as CognitoSub, u.NOME as Nome,
                u.CPF as Cpf, u.EMAIL as Email, u.TELEFONE as Telefone,
                u.ID_PERFIL as IdPerfil, u.ID_EMPRESA as IdEmpresa,
                u.DTH_CADASTRO as DthCadastro, u.DTH_ULTIMO_ACESSO as DthUltimoAcesso,
                u.STATUS as Status, p.NOME_PERFIL as NomePerfil, e.NOME_FANTASIA as NomeEmpresa
            FROM TB_USUARIO u
            INNER JOIN TB_PERFIL_USUARIO p ON u.ID_PERFIL = p.ID_PERFIL
            LEFT JOIN TB_EMPRESA e ON u.ID_EMPRESA = e.ID_EMPRESA
            {whereClause}
            ORDER BY u.DTH_CADASTRO DESC
            LIMIT @Limit OFFSET @Offset";
        
        var selectParams = new
        {
            EmpresaIdRestricao = empresaIdRestricao,
            IdEmpresa = filter.IdEmpresa,
            Cpf = filter.Cpf,
            Email = filter.Email,
            Nome = filter.Nome,
            IdPerfil = filter.Perfil.HasValue ? (int)filter.Perfil.Value : 0,
            Status = filter.Status?.ToString(),
            Limit = filter.TamanhoPagina,
            Offset = offset
        };
        
        var usuarios = await connection.QueryAsync<Usuario>(sql, selectParams);
        
        return (usuarios, total);
    }
    
    public async Task<string> CreateAsync(Usuario usuario)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            INSERT INTO TB_USUARIO (
                ID_USUARIO, COGNITO_SUB, NOME, CPF, EMAIL,
                TELEFONE, ID_PERFIL, ID_EMPRESA, DTH_CADASTRO, STATUS
            ) VALUES (
                @IdUsuario, @CognitoSub, @Nome, @Cpf, @Email,
                @Telefone, @IdPerfil, @IdEmpresa, @DthCadastro, @Status
            )";
        
        await connection.ExecuteAsync(sql, usuario);
        
        _logger.LogInformation("Usuário criado com ID: {UserId}", usuario.IdUsuario);
        
        return usuario.IdUsuario;
    }
    
    public async Task<bool> UpdateAsync(Usuario usuario)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            UPDATE TB_USUARIO SET
                NOME = @Nome,
                TELEFONE = @Telefone,
                ID_EMPRESA = @IdEmpresa,
                STATUS = @Status
            WHERE ID_USUARIO = @IdUsuario";
        
        var rowsAffected = await connection.ExecuteAsync(sql, usuario);
        
        return rowsAffected > 0;
    }
    
    public async Task UpdateLastAccessAsync(string id)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = @"
            UPDATE TB_USUARIO 
            SET DTH_ULTIMO_ACESSO = @DataAcesso 
            WHERE ID_USUARIO = @Id";
        
        await connection.ExecuteAsync(sql, new { Id = id, DataAcesso = DateTime.UtcNow });
    }
    
    public async Task<bool> CpfExistsAsync(string cpf)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = "SELECT COUNT(1) FROM TB_USUARIO WHERE CPF = @Cpf";
        
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Cpf = cpf });
        
        return count > 0;
    }
    
    public async Task<bool> EmailExistsAsync(string email)
    {
        using var connection = _connectionFactory.CreateConnection();
        
        const string sql = "SELECT COUNT(1) FROM TB_USUARIO WHERE EMAIL = @Email";
        
        var count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
        
        return count > 0;
    }
}


