using Organization.Product.Module.Application.Users.Read.GetDetails;

namespace Organization.Product.Module.UnitTests.Application.Users.Read.GetDetails;

public sealed class GetUserDetailsQueryValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when id is empty")]
    public void Validate_Should_RejectRequest_When_IdIsEmpty()
    {
        var validator = new GetUserDetailsQueryValidator();
        var request = new GetUserDetailsQuery(Guid.Empty);

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == nameof(request.Id));
    }
}
