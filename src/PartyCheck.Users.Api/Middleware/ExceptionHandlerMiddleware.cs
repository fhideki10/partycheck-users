using System.Net;
using System.Text.Json;
using PartyCheck.Users.Api.DTOs.Responses;
using PartyCheck.Users.Api;

namespace PartyCheck.Users.Api.Middleware;

/// <summary>
/// Middleware para tratamento global de exceções
/// </summary>
public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;
    
    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "Erro não tratado: {Message}", exception.Message);
        
        var (statusCode, response) = exception switch
        {
            UnauthorizedAccessException => (
                HttpStatusCode.Forbidden,
                ApiResponse.Erro(exception.Message)
            ),
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                ApiResponse.Erro(exception.Message)
            ),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                ApiResponse.Erro("Recurso não encontrado")
            ),
            ArgumentException => (
                HttpStatusCode.BadRequest,
                ApiResponse.Erro(exception.Message)
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                ApiResponse.Erro("Ocorreu um erro interno no servidor")
            )
        };
        
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        
        var json = JsonSerializer.Serialize<ApiResponse<object>>(response, AppJsonSerializerContext.Default.ApiResponseObject);
        
        await context.Response.WriteAsync(json);
    }
}

/// <summary>
/// Extension methods para registrar o middleware
/// </summary>
public static class ExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlerMiddleware>();
    }
}

