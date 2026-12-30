using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Specifications;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users.Specifications;

public sealed class UserByRoleSpecificationTests
{
    [Theory(DisplayName = "IsSatisfiedBy should match role when role differs by case")]
    [InlineData("admin", true)]
    [InlineData("User", false)]
    public void IsSatisfiedBy_Should_MatchRole_When_RoleDiffersByCase(
        string role,
        bool expected)
    {
        var user = User.Create(
            role: UserRole.Admin,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john.doe@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var specification = new UserByRoleSpecification(role);

        specification.IsSatisfiedBy(user).ShouldBe(expected);
        specification.ToExpression().Compile()(user).ShouldBe(expected);
    }
}
