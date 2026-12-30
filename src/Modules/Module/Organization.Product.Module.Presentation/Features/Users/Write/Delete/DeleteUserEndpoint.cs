using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Organization.Product.Module.Presentation.Features.Users.Write.Delete;

internal sealed class DeleteUserEndpoint : IEndpoint<UsersEndpoints>
{
    public string Route { get; } = $"/{UsersEndpoints.IdRoute}";
    public string Name { get; } = "DeleteUser";
    public string Summary { get; } = "Delete user";

    public void Map(EndpointMapBuilder builder)
    {
        builder.MapDelete(builder.Route, HandleAsync)
            .AllowAnonymous()
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.SendAsync(DeleteUserMapper.ToCommand(id), cancellationToken);

        return result.ToHttpResult(TypedResults.NoContent);
    }
}
