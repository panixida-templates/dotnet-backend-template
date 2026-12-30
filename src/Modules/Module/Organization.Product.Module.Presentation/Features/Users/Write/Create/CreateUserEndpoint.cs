using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

using Organization.Product.Module.Presentation.Features.Users.Read.GetDetails;

namespace Organization.Product.Module.Presentation.Features.Users.Write.Create;

internal sealed class CreateUserEndpoint : IEndpoint<UsersEndpoints>
{
    public string Route { get; } = "/";
    public string Name { get; } = "CreateUser";
    public string Summary { get; } = "Create user";

    public void Map(EndpointMapBuilder builder)
    {
        builder.MapPost(builder.Route, HandleAsync)
            .AllowAnonymous()
            .Produces<CreateUserResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<IResult> HandleAsync(
        CreateUserRequest request,
        IMediator mediator,
        CancellationToken cancellationToken)
    {
        var result = await mediator.SendAsync(CreateUserMapper.ToCommand(request), cancellationToken);

        return result.ToHttpResult(createdId =>
            TypedResults.CreatedAtRoute(
                value: CreateUserMapper.ToResponse(createdId),
                routeName: new GetUserDetailsEndpoint().Name,
                routeValues: new { id = createdId }));
    }
}
