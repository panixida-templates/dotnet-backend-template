using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.Application.Users.Write.Update;

public sealed class UpdateUserHandler(IUsersRepository usersRepository, TimeProvider timeProvider)
    : ICommandHandler<UpdateUserCommand, Result>, IRequireTransaction
{
    public async Task<Result> HandleAsync(
        UpdateUserCommand command,
        CancellationToken cancellationToken)
    {
        var idResult = UserId.Create(command.Id);

        if (idResult.IsFailure)
        {
            return Result.Failure(idResult.Errors);
        }

        var user = await usersRepository.GetByIdAsync(
            idResult.Value,
            cancellationToken);

        if (user is null)
        {
            return Result.Failure(
                Error.NotFound($"User with id '{command.Id}' was not found.")
                    .WithField(nameof(User)));
        }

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
            return validationResult;
        }

        user.Update(
            role: roleResult.Value,
            name: nameResult.Value,
            email: emailResult.Value,
            phone: phoneResult.Value,
            birthDate: birthDateResult.Value,
            avatar: avatarResult.Value);

        usersRepository.Update(user);

        return Result.Success();
    }
}
