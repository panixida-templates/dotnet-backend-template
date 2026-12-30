using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.Application.Users.Write.Create;

public sealed class CreateUserHandler(IUsersRepository usersRepository, TimeProvider timeProvider)
    : ICommandHandler<CreateUserCommand, Result<Guid>>
{
    public Task<Result<Guid>> HandleAsync(
        CreateUserCommand command,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var roleResult = UserRole.Create(command.Role);
        var nameResult = UserName.Create(command.Name);
        var emailResult = Email.Create(command.Email);
        var phoneResult = PhoneNumber.Create(command.Phone);
        var birthDateResult = BirthDate.Create(value: command.BirthDate, today: today);
        var avatarResult = Avatar.Create(command.Avatar);
        var validationResult = Result.Combine(
            roleResult,
            nameResult,
            emailResult,
            phoneResult,
            birthDateResult,
            avatarResult);

        if (validationResult.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(validationResult.Errors));
        }

        var user = User.Create(
            role: roleResult.Value,
            name: nameResult.Value,
            email: emailResult.Value,
            phone: phoneResult.Value,
            birthDate: birthDateResult.Value,
            avatar: avatarResult.Value);

        usersRepository.Add(user);

        return Task.FromResult(Result.Success(user.Id.Value));
    }
}
