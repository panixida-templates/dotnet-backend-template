using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Policies;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users.Policies;

public sealed class UserRoleAssignmentPolicyTests
{
    [Fact(DisplayName = "EnsureCanAssign should return failure when user changes own role")]
    public void EnsureCanAssign_Should_ReturnFailure_When_UserChangesOwnRole()
    {
        var actor = CreateUser(UserRole.User, "john.doe@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            actor,
            UserRole.Admin);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "User cannot change own role.");

        error.ShouldHaveField("Role");
    }

    [Fact(DisplayName = "EnsureCanAssign should return failure when regular user assigns privileged role")]
    public void EnsureCanAssign_Should_ReturnFailure_When_RegularUserAssignsPrivilegedRole()
    {
        var actor = CreateUser(UserRole.User, "actor@example.com");
        var target = CreateUser(UserRole.User, "target@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.Moderator);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Only admins can assign privileged roles.");

        error.ShouldHaveField("Role");
    }

    [Fact(DisplayName = "EnsureCanAssign should return failure when regular user assigns admin role")]
    public void EnsureCanAssign_Should_ReturnFailure_When_RegularUserAssignsAdminRole()
    {
        var actor = CreateUser(UserRole.Moderator, "actor@example.com");
        var target = CreateUser(UserRole.User, "target@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.Admin);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Only admins can assign privileged roles.");

        error.ShouldHaveField("Role");
    }

    [Fact(DisplayName = "EnsureCanAssign should return failure when regular user changes admin role")]
    public void EnsureCanAssign_Should_ReturnFailure_When_RegularUserChangesAdminRole()
    {
        var actor = CreateUser(UserRole.User, "actor@example.com");
        var target = CreateUser(UserRole.Admin, "target@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.User);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Only admins can change another admin role.");

        error.ShouldHaveField("Role");
    }

    [Fact(DisplayName = "EnsureCanAssign should return success when admin assigns privileged role")]
    public void EnsureCanAssign_Should_ReturnSuccess_When_AdminAssignsPrivilegedRole()
    {
        var actor = CreateUser(UserRole.Admin, "actor@example.com");
        var target = CreateUser(UserRole.User, "target@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.Moderator);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact(DisplayName = "EnsureCanAssign should return success when regular user assigns regular role to regular user")]
    public void EnsureCanAssign_Should_ReturnSuccess_When_RegularUserAssignsRegularRoleToRegularUser()
    {
        var actor = CreateUser(UserRole.Moderator, "actor@example.com");
        var target = CreateUser(UserRole.User, "target@example.com");

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.User);

        result.IsSuccess.ShouldBeTrue();
    }

    private static User CreateUser(UserRole role, string email)
    {
        return User.Create(
            role: role,
            name: UserName.Create("John Doe").Value,
            email: Email.Create(email).Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
    }
}
