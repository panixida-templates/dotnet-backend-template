using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Policies;

namespace Organization.Product.Module.UnitTests.Domain.Users.Policies;

public sealed class UserRoleAssignmentPolicyTests
{
    [Fact(DisplayName = "EnsureCanAssign should return failure when user changes own role")]
    public void EnsureCanAssign_Should_ReturnFailure_When_UserChangesOwnRole()
    {
        var actor = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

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
        var actor = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "actor@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var target = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "target@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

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
        var actor = UserFactory.Create(
            role: "Moderator",
            name: "John Doe",
            email: "actor@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var target = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "target@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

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
        var actor = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "actor@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var target = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "target@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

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
        var actor = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "actor@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var target = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "target@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.Moderator);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact(DisplayName = "EnsureCanAssign should return success when regular user assigns regular role to regular user")]
    public void EnsureCanAssign_Should_ReturnSuccess_When_RegularUserAssignsRegularRoleToRegularUser()
    {
        var actor = UserFactory.Create(
            role: "Moderator",
            name: "John Doe",
            email: "actor@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var target = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "target@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;

        var result = UserRoleAssignmentPolicy.EnsureCanAssign(
            actor,
            target,
            UserRole.User);

        result.IsSuccess.ShouldBeTrue();
    }
}
