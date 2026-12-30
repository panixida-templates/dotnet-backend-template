using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Application.Users.Write.Create;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.UnitTests.Users;

using DomainUserRole = Organization.Product.Module.Domain.Users.Enumerations.UserRole;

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
            Role: UserRole.Admin,
            Name: "  John Doe  ",
            Email: "  JOHN@EXAMPLE.COM  ",
            Phone: "  +1 (234) 567-8901  ",
            BirthDate: UserTestDates.BirthDate,
            Avatar: "https://example.com/avatar.png");

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldNotBe(Guid.Empty);
        addedUser.ShouldNotBeNull();
        addedUser.Id.Value.ShouldBe(result.Value);
        addedUser.Role.ShouldBe(DomainUserRole.Admin);
        addedUser.Role.ToEnum().ShouldBe(command.Role);
        addedUser.Name.Value.ShouldBe("John Doe");
        addedUser.Phone.Value.ShouldBe("+12345678901");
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
            Role: (UserRole)int.MaxValue,
            Name: "",
            Email: "",
            Phone: "",
            BirthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-1),
            Avatar: new string('a', 2049));

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsFailure.ShouldBeTrue();
        result.Errors.Count.ShouldBe(6);
        var roleError = result.Errors.Single(error => error.Message == $"User role '{int.MaxValue}' is invalid.");
        roleError.Type.ShouldBe(ErrorType.Validation);
        roleError.ShouldHaveField(nameof(UserRole));
        result.Errors.ShouldContain(error => error.Message == "User name cannot be empty.");
        result.Errors.ShouldContain(error => error.Message == "Email cannot be empty.");
        result.Errors.ShouldContain(error => error.Message == "Phone number cannot be empty.");
        result.Errors.ShouldContain(error => error.Message == "User must be at least 18 years old.");
        result.Errors.ShouldContain(error => error.Message == "Avatar cannot be longer than 2048 characters.");
        usersRepository.DidNotReceive()
            .Add(Arg.Any<User>());
    }
}
