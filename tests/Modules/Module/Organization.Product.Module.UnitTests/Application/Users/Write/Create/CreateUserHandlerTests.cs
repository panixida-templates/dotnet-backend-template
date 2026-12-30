using Organization.Product.Module.Application.Users.Write.Create;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Create;

public sealed class CreateUserHandlerTests
{
    [Fact(DisplayName = "HandleAsync should create user and return id when command is valid")]
    public async Task HandleAsync_Should_CreateUserAndReturnId_When_CommandIsValid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var usersRepository = Substitute.For<IUsersRepository>();
        User? addedUser = null;
        usersRepository
            .When(repository => repository.Add(Arg.Any<User>()))
            .Do(call => addedUser = call.Arg<User>());
        var handler = new CreateUserHandler(usersRepository);
        var command = new CreateUserCommand(
            Role: "Admin",
            Name: "John Doe",
            Email: "john@example.com",
            Phone: "+12345678901",
            BirthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            Avatar: "https://example.com/avatar.png");

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBe(Guid.Empty);
        addedUser.ShouldNotBeNull();
        addedUser.Id.Value.ShouldBe(result.Value);
        addedUser.Role.Name.ShouldBe("Admin");
        addedUser.Email.Value.ShouldBe("john@example.com");
        usersRepository.Received(1).Add(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should return failure and not add user when command is invalid")]
    public async Task HandleAsync_Should_ReturnFailureAndNotAddUser_When_CommandIsInvalid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var usersRepository = Substitute.For<IUsersRepository>();
        var handler = new CreateUserHandler(usersRepository);
        var command = new CreateUserCommand(
            Role: "",
            Name: "",
            Email: "invalid-email",
            Phone: "123",
            BirthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-17),
            Avatar: new string('a', 2049));

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsFailure.ShouldBeTrue();
        result.Errors.Count.ShouldBe(6);
        usersRepository.DidNotReceive()
            .Add(Arg.Any<User>());
    }
}
