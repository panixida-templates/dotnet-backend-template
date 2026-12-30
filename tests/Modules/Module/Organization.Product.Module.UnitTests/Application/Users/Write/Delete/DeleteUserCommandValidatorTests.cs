using Organization.Product.Module.Application.Users.Write.Delete;

namespace Organization.Product.Module.UnitTests.Application.Users.Write.Delete;

public sealed class DeleteUserCommandValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when id is empty")]
    public void Validate_Should_RejectRequest_When_IdIsEmpty()
    {
        var validator = new DeleteUserCommandValidator();
        var request = new DeleteUserCommand(Guid.Empty);

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == nameof(request.Id));
    }
}
