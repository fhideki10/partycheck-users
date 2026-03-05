namespace PartyCheck.Users.Api.DTOs.Responses;

/// <summary>
/// DTO padrão para respostas da API
/// </summary>
public class ApiResponse<T>
{
    public string? Mensagem { get; set; }
    public T? Dados { get; set; }
    public List<string>? Erros { get; set; }
    
    public static ApiResponse<T> Ok(T dados, string? mensagem = null)
    {
        return new ApiResponse<T>
        {
            Mensagem = mensagem,
            Dados = dados
        };
    }
    
    public static ApiResponse<T> Erro(string mensagem, List<string>? erros = null)
    {
        return new ApiResponse<T>
        {
            Mensagem = mensagem,
            Erros = erros
        };
    }
    
    public static ApiResponse<T> Erro(List<string> erros)
    {
        return new ApiResponse<T>
        {
            Mensagem = "Ocorreram erros de validação",
            Erros = erros
        };
    }
}

/// <summary>
/// DTO padrão para respostas sem dados
/// </summary>
public class ApiResponse : ApiResponse<object>
{
    public static ApiResponse Ok(string? mensagem = null)
    {
        return new ApiResponse
        {
            Mensagem = mensagem
        };
    }
    
    public new static ApiResponse Erro(string mensagem, List<string>? erros = null)
    {
        return new ApiResponse
        {
            Mensagem = mensagem,
            Erros = erros
        };
    }
}

