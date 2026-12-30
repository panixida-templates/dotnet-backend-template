using Organization.Product.Module.Application.Users.Write.Update;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Update;

public sealed class UpdateUserHandlerTests
{
    [Fact(DisplayName = "HandleAsync should return failure when id is empty")]
    public async Task HandleAsync_Should_ReturnFailure_When_IdIsEmpty()
    {
        var usersRepository = Substitute.For<IUsersRepository>();
        var handler = new UpdateUserHandler(usersRepository, new UserTestClock());
        var command = CreateCommand(Guid.Empty);

        var result = await handler.HandleAsync(command, TestContext.Current.CancellationToken);

        result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User id cannot be empty.");
        _ = usersRepository.DidNotReceive()
            .GetByIdAsync(Arg.Any<UserId>(), Arg.Any<CancellationToken>());
        usersRepository.DidNotReceive()
            .Update(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should return not found when user does not exist")]
    public async Task HandleAsync_Should_ReturnNotFound_When_UserDoesNotExist()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var userId = Guid.NewGuid();
        var usersRepository = Substitute.For<IUsersRepository>();
        usersRepository
            .GetByIdAsync(
                Arg.Is<UserId>(id => id.Value == userId),
                cancellationToken)
            .Returns(Task.FromResult<User?>(null));
        var handler = new UpdateUserHandler(usersRepository, new UserTestClock());

        var result = await handler.HandleAsync(CreateCommand(userId), cancellationToken);

        var error = result.ShouldHaveSingleError(
            ErrorType.NotFound,
            $"User with id '{userId}' was not found.");
        error.ShouldHaveField(nameof(User));
        usersRepository.DidNotReceive()
            .Update(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should return failure and not update when command is invalid")]
    public async Task HandleAsync_Should_ReturnFailureAndNotUpdate_When_CommandIsInvalid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var usersRepository = Substitute.For<IUsersRepository>();
        usersRepository
            .GetByIdAsync(user.Id, cancellationToken)
            .Returns(Task.FromResult<User?>(user));
        var handler = new UpdateUserHandler(usersRepository, new UserTestClock());
        var command = new UpdateUserCommand(
            Id: user.Id.Value,
            Role: "",
            Name: "",
            Email: "invalid-email",
            Phone: "123",
            BirthDate: UserTestClock.Today.AddYears(-18).AddDays(1),
            Avatar: new string('a', 2049));

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsFailure.ShouldBeTrue();
        result.Errors.Count.ShouldBe(6);
        user.Role.ShouldBe(UserRole.User);
        user.BirthDate.Value.ShouldBe(UserTestClock.Today.AddYears(-30));
        user.Avatar.ShouldNotBeNull();
        user.Avatar.Value.ShouldBe("https://example.com/avatar.png");
        user.GetDomainEvents().ShouldBeEmpty();
        user.Name.Value.ShouldBe("John Doe");
        user.Email.Value.ShouldBe("john@example.com");
        user.Phone.Value.ShouldBe("+12345678901");
        usersRepository.DidNotReceive()
            .Update(Arg.Any<User>());
    }

    [Fact(DisplayName = "HandleAsync should update user when command is valid")]
    public async Task HandleAsync_Should_UpdateUser_When_CommandIsValid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("old@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var usersRepository = Substitute.For<IUsersRepository>();
        usersRepository
            .GetByIdAsync(user.Id, cancellationToken)
            .Returns(Task.FromResult<User?>(user));
        var handler = new UpdateUserHandler(usersRepository, new UserTestClock());
        var newBirthDate = UserTestClock.Today.AddYears(-40);
        var command = new UpdateUserCommand(
            Id: user.Id.Value,
            Role: "Moderator",
            Name: "Jane Doe",
            Email: "new@example.com",
            Phone: "+19876543210",
            BirthDate: newBirthDate,
            Avatar: null);

        var result = await handler.HandleAsync(command, cancellationToken);

        result.IsSuccess.ShouldBeTrue();
        user.Role.Name.ShouldBe("Moderator");
        user.Name.Value.ShouldBe("Jane Doe");
        user.Email.Value.ShouldBe("new@example.com");
        user.Phone.Value.ShouldBe("+19876543210");
        user.BirthDate.Value.ShouldBe(newBirthDate);
        user.Avatar.ShouldBeNull();
        usersRepository.Received(1).Update(user);
    }

    private static UpdateUserCommand CreateCommand(Guid id)
    {
        return new UpdateUserCommand(
            Id: id,
            Role: "User",
            Name: "John Doe",
            Email: "john@example.com",
            Phone: "+12345678901",
            BirthDate: UserTestClock.Today.AddYears(-30),
            Avatar: null);
    }
}
