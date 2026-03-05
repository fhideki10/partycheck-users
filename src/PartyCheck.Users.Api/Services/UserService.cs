using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.DTOs.Responses;
using PartyCheck.Users.Api.Infrastructure.Auth;
using PartyCheck.Users.Api.Models;
using PartyCheck.Users.Api.Models.Enums;
using PartyCheck.Users.Api.Repositories;

namespace PartyCheck.Users.Api.Services;

/// <summary>
/// Serviço de gestão de usuários
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ICognitoService _cognitoService;
    private readonly IUserContextAccessor _userContextAccessor;
    private readonly ILogger<UserService> _logger;
    
    public UserService(
        IUserRepository userRepository,
        ICognitoService cognitoService,
        IUserContextAccessor userContextAccessor,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _cognitoService = cognitoService;
        _userContextAccessor = userContextAccessor;
        _logger = logger;
    }
    
    public async Task<UserResponse> CreateAsync(CreateUserRequest request)
    {
        var userContext = _userContextAccessor.UserContext
            ?? throw new UnauthorizedAccessException("Usuário não autenticado");
        
        // Valida permissões
        ValidateCreatePermissions(userContext, request);
        
        // Valida se CPF já existe
        if (await _userRepository.CpfExistsAsync(request.Cpf))
        {
            throw new InvalidOperationException("CPF já cadastrado no sistema");
        }
        
        // Valida se email já existe
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            throw new InvalidOperationException("Email já cadastrado no sistema");
        }
        
        // Cria usuário no Cognito
        var cognitoSub = await _cognitoService.CreateUserAsync(
            request.Email, 
            request.Senha, 
            request.Nome);
        
        try
        {
            // Adiciona ao grupo do Cognito
            await _cognitoService.AddUserToGroupAsync(request.Email, request.Perfil);
            
            // Cria usuário no banco
            var usuario = new Usuario
            {
                IdUsuario = Guid.NewGuid().ToString(),
                CognitoSub = cognitoSub,
                Nome = request.Nome,
                Cpf = request.Cpf,
                Email = request.Email,
                Telefone = request.Telefone,
                IdPerfil = (int)request.Perfil,
                IdEmpresa = request.IdEmpresa,
                DthCadastro = DateTime.UtcNow,
                Status = UserStatus.ATIVO.ToString()
            };
            
            await _userRepository.CreateAsync(usuario);
            
            // Busca usuário criado com joins
            var createdUser = await _userRepository.GetByIdAsync(usuario.IdUsuario);
            
            _logger.LogInformation("Usuário criado: {UserId}, Email: {Email}", usuario.IdUsuario, request.Email);
            
            return UserResponse.FromEntity(createdUser!);
        }
        catch (Exception ex)
        {
            // Rollback: remove usuário do Cognito em caso de erro
            _logger.LogError(ex, "Erro ao criar usuário no banco, removendo do Cognito: {Email}", request.Email);
            
            try
            {
                await _cognitoService.DeleteUserAsync(request.Email);
            }
            catch (Exception rollbackEx)
            {
                _logger.LogError(rollbackEx, "Erro ao fazer rollback do usuário no Cognito: {Email}", request.Email);
            }
            
            throw;
        }
    }
    
    public async Task<UserResponse?> GetByIdAsync(string id)
    {
        var userContext = _userContextAccessor.UserContext
            ?? throw new UnauthorizedAccessException("Usuário não autenticado");
        
        var usuario = await _userRepository.GetByIdAsync(id);
        
        if (usuario == null)
            return null;
        
        // Valida acesso
        if (!userContext.CanAccessCompany(usuario.IdEmpresa) && userContext.UserId != id)
        {
            throw new UnauthorizedAccessException("Você não tem permissão para acessar este usuário");
        }
        
        return UserResponse.FromEntity(usuario);
    }
    
    public async Task<UserResponse?> GetCurrentUserAsync()
    {
        var userContext = _userContextAccessor.UserContext
            ?? throw new UnauthorizedAccessException("Usuário não autenticado");
        
        var usuario = await _userRepository.GetByCognitoSubAsync(userContext.CognitoSub);
        
        if (usuario == null)
            return null;
        
        // Atualiza último acesso
        await _userRepository.UpdateLastAccessAsync(usuario.IdUsuario);
        
        return UserResponse.FromEntity(usuario);
    }
    
    public async Task<PagedResponse<UserResponse>> GetAllAsync(UserFilterRequest filter)
    {
        var userContext = _userContextAccessor.UserContext
            ?? throw new UnauthorizedAccessException("Usuário não autenticado");
        
        // Define restrição de empresa baseado no perfil
        string? empresaIdRestricao = null;
        
        if (!userContext.IsBackofficeAdmin)
        {
            // Não-admins só podem ver usuários da sua empresa
            empresaIdRestricao = userContext.EmpresaId;
            
            if (string.IsNullOrEmpty(empresaIdRestricao))
            {
                throw new UnauthorizedAccessException("Usuário não está vinculado a uma empresa");
            }
        }
        
        var (usuarios, total) = await _userRepository.GetAllAsync(filter, empresaIdRestricao);
        
        return new PagedResponse<UserResponse>
        {
            Dados = usuarios.Select(UserResponse.FromEntity),
            PaginaAtual = filter.Pagina,
            TamanhoPagina = filter.TamanhoPagina,
            TotalRegistros = total
        };
    }
    
    public async Task<UserResponse?> UpdateAsync(string id, UpdateUserRequest request)
    {
        var userContext = _userContextAccessor.UserContext
            ?? throw new UnauthorizedAccessException("Usuário não autenticado");
        
        var usuario = await _userRepository.GetByIdAsync(id);
        
        if (usuario == null)
            return null;
        
        // Valida permissões
        var targetProfile = (UserProfile)usuario.IdPerfil;
        
        if (!userContext.CanManageUser(usuario.IdEmpresa, targetProfile) && userContext.UserId != id)
        {
            throw new UnauthorizedAccessException("Você não tem permissão para alterar este usuário");
        }
        
        // Usuário comum só pode alterar nome e telefone próprios
        if (!userContext.IsBackofficeAdmin && !userContext.IsCompanyAdmin && userContext.UserId == id)
        {
            if (request.Status.HasValue || !string.IsNullOrEmpty(request.IdEmpresa))
            {
                throw new UnauthorizedAccessException("Você não tem permissão para alterar estes campos");
            }
        }
        
        // CompanyAdmin não pode alterar empresa
        if (userContext.IsCompanyAdmin && !userContext.IsBackofficeAdmin)
        {
            if (!string.IsNullOrEmpty(request.IdEmpresa) && request.IdEmpresa != usuario.IdEmpresa)
            {
                throw new UnauthorizedAccessException("Você não tem permissão para alterar a empresa do usuário");
            }
        }
        
        // Aplica alterações
        if (!string.IsNullOrEmpty(request.Nome))
        {
            usuario.Nome = request.Nome;
            await _cognitoService.UpdateUserAttributesAsync(usuario.Email, request.Nome);
        }
        
        if (request.Telefone != null)
        {
            usuario.Telefone = request.Telefone;
        }
        
        if (!string.IsNullOrEmpty(request.IdEmpresa) && userContext.IsBackofficeAdmin)
        {
            usuario.IdEmpresa = request.IdEmpresa;
        }
        
        if (request.Status.HasValue)
        {
            var oldStatus = Enum.Parse<UserStatus>(usuario.Status);
            usuario.Status = request.Status.Value.ToString();
            
            // Sincroniza status com Cognito
            if (request.Status.Value == UserStatus.BLOQUEADO || request.Status.Value == UserStatus.INATIVO)
            {
                await _cognitoService.DisableUserAsync(usuario.Email);
            }
            else if (oldStatus != UserStatus.ATIVO && request.Status.Value == UserStatus.ATIVO)
            {
                await _cognitoService.EnableUserAsync(usuario.Email);
            }
        }
        
        await _userRepository.UpdateAsync(usuario);
        
        // Busca usuário atualizado com joins
        var updatedUser = await _userRepository.GetByIdAsync(id);
        
        _logger.LogInformation("Usuário atualizado: {UserId}", id);
        
        return UserResponse.FromEntity(updatedUser!);
    }
    
    private void ValidateCreatePermissions(UserContext userContext, CreateUserRequest request)
    {
        // Apenas Admin pode criar outros Admins
        if (request.Perfil == UserProfile.Admin && !userContext.IsBackofficeAdmin)
        {
            throw new UnauthorizedAccessException("Apenas administradores podem criar outros administradores");
        }
        
        // CompanyAdmin só pode criar usuários da sua empresa
        if (userContext.IsCompanyAdmin && !userContext.IsBackofficeAdmin)
        {
            if (string.IsNullOrEmpty(request.IdEmpresa) || request.IdEmpresa != userContext.EmpresaId)
            {
                throw new UnauthorizedAccessException("Você só pode criar usuários para sua empresa");
            }
        }
        
        // PartyOwner não pode criar usuários
        if (userContext.IsPartyOwner && !userContext.IsCompanyAdmin && !userContext.IsBackofficeAdmin)
        {
            throw new UnauthorizedAccessException("Você não tem permissão para criar usuários");
        }
        
        // CompanyAdmin e PartyOwner precisam ter empresa definida
        if ((request.Perfil == UserProfile.CompanyAdmin || request.Perfil == UserProfile.PartyOwner) 
            && string.IsNullOrEmpty(request.IdEmpresa))
        {
            throw new InvalidOperationException("ID da empresa é obrigatório para este tipo de usuário");
        }
    }
}


