using System.Text.Json.Serialization;
using Amazon.Lambda.APIGatewayEvents;
using PartyCheck.Users.Api.DTOs.Requests;
using PartyCheck.Users.Api.DTOs.Responses;

namespace PartyCheck.Users.Api;

// Contexto separado para os tipos do Lambda runtime (usa PascalCase — não aplicar CamelCase aqui)
[JsonSerializable(typeof(APIGatewayProxyRequest))]
[JsonSerializable(typeof(APIGatewayProxyResponse))]
public partial class LambdaEventSerializerContext : JsonSerializerContext;

[JsonSerializable(typeof(CreateUserRequest))]
[JsonSerializable(typeof(UpdateUserRequest))]
[JsonSerializable(typeof(UserFilterRequest))]
[JsonSerializable(typeof(UserResponse))]
[JsonSerializable(typeof(ApiResponse<object>), TypeInfoPropertyName = "ApiResponseObject")]
[JsonSerializable(typeof(ApiResponse<UserResponse>))]
[JsonSerializable(typeof(ApiResponse<PagedResponse<UserResponse>>))]
[JsonSerializable(typeof(PagedResponse<UserResponse>))]
[JsonSerializable(typeof(HealthResponse))]
[JsonSerializable(typeof(PingResponse))]
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    UseStringEnumConverter = true)]
public partial class AppJsonSerializerContext : JsonSerializerContext;

public class HealthResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Service { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
}

public class PingResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
