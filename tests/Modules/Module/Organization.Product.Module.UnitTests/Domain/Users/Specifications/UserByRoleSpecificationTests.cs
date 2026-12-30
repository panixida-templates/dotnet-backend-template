using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Specifications;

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
        var user = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var specification = new UserByRoleSpecification(role);

        specification.IsSatisfiedBy(user).ShouldBe(expected);
        specification.ToExpression().Compile()(user).ShouldBe(expected);
    }
}
