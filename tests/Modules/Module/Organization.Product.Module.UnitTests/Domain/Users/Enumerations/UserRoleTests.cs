using Organization.Product.Module.Domain.Users.Enumerations;

namespace Organization.Product.Module.UnitTests.Domain.Users.Enumerations;

public sealed class UserRoleTests
{
    [Theory(DisplayName = "Create should return role when value is declared")]
    [InlineData("User")]
    [InlineData(" Admin ")]
    [InlineData("Moderator")]
    public void Create_Should_ReturnRole_When_ValueIsDeclared(string role)
    {
        var result = UserRole.Create(role);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Name.ShouldBe(role.Trim());
    }

    [Fact(DisplayName = "Create should return failure when role is empty")]
    public void Create_Should_ReturnFailure_When_RoleIsEmpty()
    {
        var value = " ";

        var result = UserRole.Create(value);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User role cannot be empty.");

        error.ShouldHaveField(nameof(UserRole));
    }

    [Fact(DisplayName = "Create should return failure when role is not declared")]
    public void Create_Should_ReturnFailure_When_RoleIsNotDeclared()
    {
        var value = "Unknown";

        var result = UserRole.Create(value);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User role 'Unknown' is invalid.");

        error.ShouldHaveField(nameof(UserRole));
    }

    [Fact(DisplayName = "GetAll should return declared roles in id order when called")]
    public void GetAll_Should_ReturnRolesInIdOrder_When_Called()
    {
        var roles = UserRole.GetAll();

        roles.ShouldBe([UserRole.User, UserRole.Admin, UserRole.Moderator]);
    }

    [Fact(DisplayName = "FromId should return the matching role when id is declared")]
    public void FromId_Should_ReturnMatchingRole_When_IdIsDeclared()
    {
        var role = UserRole.FromId(UserRole.Admin.Id);

        role.ShouldBeSameAs(UserRole.Admin);
    }

    [Fact(DisplayName = "FromName should trim the role name when whitespace surrounds it")]
    public void FromName_Should_TrimName_When_WhitespaceSurroundsIt()
    {
        var role = UserRole.FromName(" Moderator ");

        role.ShouldBeSameAs(UserRole.Moderator);
    }

    [Fact(DisplayName = "TryFromId should return false when id is unknown")]
    public void TryFromId_Should_ReturnFalse_When_IdIsUnknown()
    {
        var found = UserRole.TryFromId(int.MaxValue, out var role);

        found.ShouldBeFalse();
        role.ShouldBeNull();
    }

    [Fact(DisplayName = "TryFromName should return false when name is unknown")]
    public void TryFromName_Should_ReturnFalse_When_NameIsUnknown()
    {
        var found = UserRole.TryFromName("Unknown", out var role);

        found.ShouldBeFalse();
        role.ShouldBeNull();
    }
}
