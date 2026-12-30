using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Policies;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.UnitTests.Domain.Users.Policies;

public sealed class UserProfileCompletionPolicyTests
{
    [Fact(DisplayName = "EnsureCompleted should return success when user is regular and avatar is not provided")]
    public void EnsureCompleted_Should_ReturnSuccess_When_UserIsRegularAndAvatarIsNotProvided()
    {
        var today = new DateOnly(year: 2020, month: 6, day: 15);
        var user = CreateUser(UserRole.User, today.AddYears(-20), null);

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact(DisplayName = "EnsureCompleted should return failure when privileged user has no avatar")]
    public void EnsureCompleted_Should_ReturnFailure_When_PrivilegedUserHasNoAvatar()
    {
        var today = new DateOnly(year: 2020, month: 6, day: 15);
        var user = CreateUser(UserRole.Admin, today.AddYears(-30), null);

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Privileged users must have an avatar.");

        error.ShouldHaveField("Avatar");
    }

    [Fact(DisplayName = "EnsureCompleted should return failure when privileged user is below the required age")]
    public void EnsureCompleted_Should_ReturnFailure_When_PrivilegedUserIsBelowTheRequiredAge()
    {
        var today = new DateOnly(year: 2020, month: 6, day: 15);
        var user = CreateUser(UserRole.Moderator, today.AddYears(-20), "https://example.com/avatar.png");

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        var error = result.ShouldHaveSingleError(
            ErrorType.Validation,
            "Privileged users must be at least 21 years old.");

        error.ShouldHaveField("BirthDate");
    }

    [Fact(DisplayName = "EnsureCompleted should return success when privileged user has avatar and is old enough")]
    public void EnsureCompleted_Should_ReturnSuccess_When_PrivilegedUserHasAvatarAndIsOldEnough()
    {
        var today = new DateOnly(year: 2020, month: 6, day: 15);
        var user = CreateUser(UserRole.Admin, today.AddYears(-21), "https://example.com/avatar.png");

        var result = UserProfileCompletionPolicy.EnsureCompleted(user, today);

        result.IsSuccess.ShouldBeTrue();
    }

    private static User CreateUser(UserRole role, DateOnly birthDate, string? avatar)
    {
        return User.Create(
            role: role,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john.doe@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(birthDate).Value,
            avatar: Avatar.Create(avatar).Value);
    }
}
