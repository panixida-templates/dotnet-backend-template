using Organization.Product.Module.Application.Users.Write.Delete;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Delete;

public sealed class DeleteUserHandlerTests
{
    [Fact(DisplayName = "HandleAsync should return failure when id is empty")]
    public async Task HandleAsync_Should_ReturnFailure_When_IdIsEmpty()
    {
        var usersRepository = Substitute.For<IUsersRepository>();
        var handler = new DeleteUserHandler(usersRepository);
        var command = new DeleteUserCommand(Id: Guid.Empty);

        var result = await handler.HandleAsync(command, TestContext.Current.CancellationToken);

        result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User id cannot be empty.");
        _ = usersRepository.DidNotReceive()
            .GetByIdAsync(Arg.Any<UserId>(), Arg.Any<CancellationToken>());
        usersRepository.DidNotReceive()
            .Delete(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should return not found when user does not exist")]
    public async Task HandleAsync_Should_ReturnNotFound_When_UserDoesNotExist()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var id = Guid.NewGuid();
        var usersRepository = Substitute.For<IUsersRepository>();
        usersRepository
            .GetByIdAsync(
                Arg.Is<UserId>(userId => userId.Value == id),
                cancellationToken)
            .Returns(Task.FromResult<User?>(null));
        var handler = new DeleteUserHandler(usersRepository);
        var command = new DeleteUserCommand(Id: id);

        var result = await handler.HandleAsync(command, cancellationToken);

        result.ShouldHaveSingleError(
            ErrorType.NotFound,
            $"User with id '{id}' was not found.");
        usersRepository.DidNotReceive()
            .Delete(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should delete user when user exists")]
    public async Task HandleAsync_Should_DeleteUser_When_UserExists()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john.doe@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var usersRepository = Substitute.For<IUsersRepository>();
        usersRepository
            .GetByIdAsync(user.Id, cancellationToken)
            .Returns(Task.FromResult<User?>(user));
        var handler = new DeleteUserHandler(usersRepository);
        var command = new DeleteUserCommand(Id: user.Id.Value);

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsSuccess.ShouldBeTrue();
        usersRepository.Received(1).Delete(user);
    }
}
