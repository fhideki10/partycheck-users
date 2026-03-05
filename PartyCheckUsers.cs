// C# file-based Lambda functions can be deployed to Lambda using the
// .NET Tool Amazon.Lambda.Tools version 6.0.0 or later.
//
// Command to deploy function
//    dotnet lambda deploy-function <lambda-function-name> PartyCheckUsers.cs --function-runtime provided.al2023

#:package Amazon.Lambda.Core@2.8.0
#:package Amazon.Lambda.RuntimeSupport@1.14.1
#:package Amazon.Lambda.Serialization.SystemTextJson@2.4.4
#:package Amazon.Lambda.APIGatewayEvents@2.7.1

#:property TargetFramework=net10.0
#:property AssemblyName=bootstrap
#:property InvariantGlobalization=true

using Amazon.Lambda.Core;
using Amazon.Lambda.RuntimeSupport;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.Lambda.APIGatewayEvents;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

var handler = (APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context) =>
{
    context.Logger.LogInformation($"Method={request.RequestContext.Http.Method} Path={request.RawPath} PathParams={string.Join(", ", request.PathParameters?.Select(kv => $"{kv.Key}={kv.Value}") ?? [])}");

    return Router.Route(request);
};

await LambdaBootstrapBuilder.Create(handler, new SourceGeneratorLambdaJsonSerializer<LambdaSerializerContext>())
        .Build()
        .RunAsync();

static class Router
{
    public static APIGatewayHttpApiV2ProxyResponse Route(APIGatewayHttpApiV2ProxyRequest request) =>
        (request.RequestContext.Http.Method.ToUpper(), request.RawPath.TrimEnd('/')) switch
        {
            ("GET",  "/users")      => UserController.GetAll(),
            ("GET",  "/users/{id}") => UserController.GetById(request.PathParameters?["id"]),
            ("POST", "/users")      => UserController.Create(request.Body),
            _                       => Responses.NotFound("Route not found")
        };
}

static class UserController
{
    public static APIGatewayHttpApiV2ProxyResponse GetAll()
    {
        var users = new[] { new User(1, "Alice"), new User(2, "Bob") };
        return Responses.Ok(users, LambdaSerializerContext.Default.UserArray);
    }

    public static APIGatewayHttpApiV2ProxyResponse GetById(string? id)
    {
        if (!int.TryParse(id, out var parsedId))
            return Responses.BadRequest("Invalid id");

        return Responses.Ok(new User(parsedId, "Alice"), LambdaSerializerContext.Default.User);
    }

    public static APIGatewayHttpApiV2ProxyResponse Create(string? body)
    {
        if (string.IsNullOrEmpty(body))
            return Responses.BadRequest("Body is required");

        var user = JsonSerializer.Deserialize(body, LambdaSerializerContext.Default.User);
        if (user is null)
            return Responses.BadRequest("Invalid body");

        return Responses.Created(user, LambdaSerializerContext.Default.User);
    }
}

static class Responses
{
    static readonly Dictionary<string, string> JsonHeader = new() { ["Content-Type"] = "application/json" };

    public static APIGatewayHttpApiV2ProxyResponse Ok<T>(T body, JsonTypeInfo<T> typeInfo) =>
        Build(HttpStatusCode.OK, JsonSerializer.Serialize(body, typeInfo));

    public static APIGatewayHttpApiV2ProxyResponse Created<T>(T body, JsonTypeInfo<T> typeInfo) =>
        Build(HttpStatusCode.Created, JsonSerializer.Serialize(body, typeInfo));

    public static APIGatewayHttpApiV2ProxyResponse BadRequest(string message) =>
        Build(HttpStatusCode.BadRequest, message);

    public static APIGatewayHttpApiV2ProxyResponse NotFound(string message) =>
        Build(HttpStatusCode.NotFound, message);

    static APIGatewayHttpApiV2ProxyResponse Build(HttpStatusCode status, string body) => new()
    {
        StatusCode = (int)status,
        Body = body,
        Headers = JsonHeader
    };
}

public record User(int Id, string Name);

// Registre aqui todos os tipos que você serializa/desserializa.
// APIGatewayProxyRequest/Response são tratados internamente pelo SourceGeneratorLambdaJsonSerializer.
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyRequest))]
[JsonSerializable(typeof(APIGatewayHttpApiV2ProxyResponse))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(User[]))]
public partial class LambdaSerializerContext : JsonSerializerContext { }
