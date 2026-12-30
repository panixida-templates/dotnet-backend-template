using Organization.Product.Module.Application.Users.Write.Create;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Create;

public sealed class CreateUserCommandValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when email is invalid")]
    public void Validate_Should_RejectRequest_When_EmailIsInvalid()
    {
        var validator = new CreateUserCommandValidator(new UserTestClock());
        var request = new CreateUserCommand(
            Role: "Admin",
            Name: "Alice",
            Email: "invalid",
            Phone: "+12345678901",
            BirthDate: new DateOnly(year: 1990, month: 1, day: 1),
            Avatar: null);

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == nameof(request.Email));
    }

    [Fact(DisplayName = "Validate should accept the birth date when the user turns eighteen")]
    public void Validate_Should_AcceptTheBirthDate_When_TheUserTurnsEighteen()
    {
        var clock = Substitute.For<TimeProvider>();
        var birthday = new UserTestClock().GetUtcNow();
        clock.GetUtcNow().Returns(birthday.AddDays(-1));
        var validator = new CreateUserCommandValidator(clock);
        var request = new CreateUserCommand(
            Role: "User",
            Name: "Alice",
            Email: "alice@example.com",
            Phone: "+12345678901",
            BirthDate: UserTestClock.Today.AddYears(-18),
            Avatar: null);

        var before = validator.Validate(request);
        clock.GetUtcNow().Returns(birthday);
        var onBirthday = validator.Validate(request);

        before.Errors.ShouldHaveSingleItem().PropertyName.ShouldBe(nameof(request.BirthDate));
        onBirthday.IsValid.ShouldBeTrue();
    }
}
