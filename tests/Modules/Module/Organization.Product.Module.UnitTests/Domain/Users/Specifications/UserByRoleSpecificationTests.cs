using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Specifications;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Module.UnitTests.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users.Specifications;

public sealed class UserByRoleSpecificationTests
{
    [Theory(DisplayName = "IsSatisfiedBy should compare roles when a role is specified")]
    [InlineData(nameof(UserRole.Admin), true)]
    [InlineData(nameof(UserRole.User), false)]
    public void IsSatisfiedBy_Should_CompareRoles_When_ARoleIsSpecified(
        string role,
        bool expected)
    {
        var user = User.Create(
            role: UserRole.Admin,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john.doe@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(UserTestDates.BirthDate).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var specification = new UserByRoleSpecification(UserRole.FromName(role));

        specification.IsSatisfiedBy(user).ShouldBe(expected);
        specification.ToExpression().Compile()(user).ShouldBe(expected);
    }
}
