using Organization.Product.Module.Application.Users.Write.Update;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Update;

public sealed class UpdateUserCommandValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when email is invalid")]
    public void Validate_Should_RejectRequest_When_EmailIsInvalid()
    {
        var validator = new UpdateUserCommandValidator();
        var request = new UpdateUserCommand(
            Id: Guid.NewGuid(),
            Role: "Admin",
            Name: "Alice",
            Email: "invalid",
            Phone: "+12345678901",
            BirthDate: new DateOnly(year: 1990, month: 1, day: 1),
            Avatar: null);

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == nameof(request.Email));
    }
}
