using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Policies;

namespace Organization.Product.Module.UnitTests.Domain.Users.Policies;

public sealed class UserProfileCompletionPolicyTests
{
    [Fact(DisplayName = "EnsureCompleted should return success when user is regular and avatar is not provided")]
    public void EnsureCompleted_Should_ReturnSuccess_When_UserIsRegularAndAvatarIsNotProvided()
    {
        var today = DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime);
        var user = UserFactory.Create(
            role: "User",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: today.AddYears(-20),
            avatar: null).Value;

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact(DisplayName = "EnsureCompleted should return failure when privileged user has no avatar")]
    public void EnsureCompleted_Should_ReturnFailure_When_PrivilegedUserHasNoAvatar()
    {
        var today = DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime);
        var user = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: today.AddYears(-30),
            avatar: null).Value;

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Privileged users must have an avatar.");

        error.ShouldHaveField("Avatar");
    }

    [Fact(DisplayName = "EnsureCompleted should return failure when privileged user is below the required age")]
    public void EnsureCompleted_Should_ReturnFailure_When_PrivilegedUserIsBelowTheRequiredAge()
    {
        var today = DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime);
        var user = UserFactory.Create(
            role: "Moderator",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: today.AddYears(-20),
            avatar: "https://example.com/avatar.png").Value;

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Privileged users must be at least 21 years old.");

        error.ShouldHaveField("BirthDate");
    }

    [Fact(DisplayName = "EnsureCompleted should return success when privileged user has avatar and is old enough")]
    public void EnsureCompleted_Should_ReturnSuccess_When_PrivilegedUserHasAvatarAndIsOldEnough()
    {
        var today = DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime);
        var user = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "john.doe@example.com",
            phone: "+12345678901",
            birthDate: today.AddYears(-21),
            avatar: "https://example.com/avatar.png").Value;

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        result.IsSuccess.ShouldBeTrue();
    }
}
