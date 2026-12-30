using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Specifications;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users.Specifications;

public sealed class UserBySearchQuerySpecificationTests
{
    [Theory(DisplayName = "IsSatisfiedBy should match name or email when search query is provided")]
    [InlineData("John", true)]
    [InlineData("john@example.com", true)]
    [InlineData("12345678901", false)]
    public void IsSatisfiedBy_Should_MatchNameOrEmail_When_SearchQueryIsProvided(
        string searchQuery,
        bool expected)
    {
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var specification = new UserBySearchQuerySpecification(searchQuery);

        specification.IsSatisfiedBy(user).ShouldBe(expected);
        specification.ToExpression().Compile()(user).ShouldBe(expected);
    }
}
