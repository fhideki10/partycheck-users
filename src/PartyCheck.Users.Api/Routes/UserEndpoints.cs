using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.DTOs.Responses;
using PartyCheck.Users.Api.Services;

namespace PartyCheck.Users.Api.Routes;

public static class UserEndpoints
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapPost("/", Create);
        group.MapGet("/me", GetCurrentUser);
        group.MapGet("/", GetAll);
        group.MapGet("/{id}", GetById);
        group.MapPut("/me", UpdateCurrentUser);
        group.MapPut("/{id}", Update);
    }

    private static async Task<IResult> Create(CreateUserRequest request, IUserService userService)
    {
        var errors = Validate(request);
        if (errors.Count > 0)
            return TypedResults.BadRequest(ApiResponse<UserResponse>.Erro(errors));

        var user = await userService.CreateAsync(request);
        return TypedResults.Created($"/api/v1/users/{user.Id}", ApiResponse<UserResponse>.Ok(user, "Usuário criado com sucesso"));
    }

    private static async Task<IResult> GetCurrentUser(IUserService userService)
    {
        var user = await userService.GetCurrentUserAsync();
        return user is null
            ? TypedResults.NotFound(ApiResponse<UserResponse>.Erro("Usuário não encontrado"))
            : TypedResults.Ok(ApiResponse<UserResponse>.Ok(user));
    }

    private static async Task<IResult> GetById(string id, IUserService userService)
    {
        var user = await userService.GetByIdAsync(id);
        return user is null
            ? TypedResults.NotFound(ApiResponse<UserResponse>.Erro("Usuário não encontrado"))
            : TypedResults.Ok(ApiResponse<UserResponse>.Ok(user));
    }

    private static async Task<IResult> GetAll([AsParameters] UserFilterRequest filter, IUserService userService)
    {
        var result = await userService.GetAllAsync(filter);
        return TypedResults.Ok(ApiResponse<PagedResponse<UserResponse>>.Ok(result));
    }

    private static async Task<IResult> Update(string id, UpdateUserRequest request, IUserService userService)
    {
        var user = await userService.UpdateAsync(id, request);
        return user is null
            ? TypedResults.NotFound(ApiResponse<UserResponse>.Erro("Usuário não encontrado"))
            : TypedResults.Ok(ApiResponse<UserResponse>.Ok(user, "Usuário atualizado com sucesso"));
    }

    private static async Task<IResult> UpdateCurrentUser(UpdateUserRequest request, IUserService userService)
    {
        var currentUser = await userService.GetCurrentUserAsync();
        if (currentUser is null)
            return TypedResults.NotFound(ApiResponse<UserResponse>.Erro("Usuário não encontrado"));

        var user = await userService.UpdateAsync(currentUser.Id, request);
        return TypedResults.Ok(ApiResponse<UserResponse>.Ok(user!, "Usuário atualizado com sucesso"));
    }

    private static List<string> Validate(CreateUserRequest req)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(req.Nome))
            errors.Add("O nome é obrigatório");
        else if (req.Nome.Length < 3 || req.Nome.Length > 100)
            errors.Add("O nome deve ter entre 3 e 100 caracteres");

        if (string.IsNullOrWhiteSpace(req.Cpf))
            errors.Add("O CPF é obrigatório");
        else if (req.Cpf.Length != 11 || !IsAllDigits(req.Cpf))
            errors.Add("O CPF deve conter exatamente 11 dígitos numéricos");

        if (string.IsNullOrWhiteSpace(req.Email))
            errors.Add("O email é obrigatório");

        if (string.IsNullOrWhiteSpace(req.Senha))
            errors.Add("A senha é obrigatória");
        else if (req.Senha.Length < 8 || req.Senha.Length > 50)
            errors.Add("A senha deve ter entre 8 e 50 caracteres");

        return errors;
    }

    private static bool IsAllDigits(string s)
    {
        foreach (var c in s)
            if (c < '0' || c > '9') return false;
        return true;
    }
}
