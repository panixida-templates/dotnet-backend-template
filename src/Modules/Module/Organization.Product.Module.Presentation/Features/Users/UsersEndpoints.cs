using Asp.Versioning;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Presentation.Features.Users;

internal sealed class UsersEndpoints : IEndpointGroup
{
    internal const string IdRoute = "{id:guid}";

    public string Route { get; } = "users";
    public string Name { get; } = "Users";
    public ApiVersion ApiVersion { get; } = new(1, 0);

    public void Map(IEndpointRouteBuilder endpoints)
    {
        EndpointMapper.MapGroupEndpoints<UsersEndpoints>(endpoints)
            .AllowAnonymous()
            .AddOpenApiOperationTransformer(async (_, context, cancellationToken) =>
            {
                var schema = await context.GetOrCreateSchemaAsync(
                    typeof(UserRole),
                    cancellationToken: cancellationToken);
                context.Document?.AddComponent(nameof(UserRole), schema);
            });
    }
}
