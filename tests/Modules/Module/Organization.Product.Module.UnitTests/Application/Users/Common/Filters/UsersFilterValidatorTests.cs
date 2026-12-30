using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Application.Users.Common.Filters;

namespace Organization.Product.Module.UnitTests.Application.Users.Common.Filters;

public sealed class UsersFilterValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when role is undefined")]
    public void Validate_Should_RejectRequest_When_RoleIsUndefined()
    {
        var validator = new UsersFilterValidator();
        var request = new UsersFilter((UserRole)int.MaxValue);

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == nameof(request.Role));
    }
}
