using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;

namespace Organization.Product.Module.Application.Users.Write.Create;

public sealed class CreateUserHandler(IUsersRepository usersRepository)
    : ICommandHandler<CreateUserCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var userResult = UserFactory.Create(
            role: command.Role,
            name: command.Name,
            email: command.Email,
            phone: command.Phone,
            birthDate: command.BirthDate,
            avatar: command.Avatar);

        if (userResult.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(userResult.Errors));
        }

        usersRepository.Add(userResult.Value);

        return Task.FromResult(Result.Success(userResult.Value.Id.Value));
    }
}
