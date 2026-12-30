using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Events;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.UnitTests.Domain.Users;

public sealed class UserTests
{
    [Fact(DisplayName = "Create should create user with normalized values when input is valid")]
    public void Create_Should_CreateUserWithNormalizedValues_When_InputIsValid()
    {
        var birthDate = UserTestClock.Today.AddYears(-30);

        var user = User.Create(
            role: UserRole.Create(" Admin ").Value,
            name: UserName.Create("  John Doe  ").Value,
            email: Email.Create("  JOHN.DOE@EXAMPLE.COM  ").Value,
            phone: PhoneNumber.Create("  +1 (234) 567-8901  ").Value,
            birthDate: BirthDate.Create(value: birthDate, today: UserTestClock.Today).Value,
            avatar: Avatar.Create("  https://example.com/avatar.png  ").Value);

        user.Id.Value.ShouldNotBe(Guid.Empty);
        user.Role.ShouldBe(UserRole.Admin);
        user.Name.Value.ShouldBe("John Doe");
        user.Email.Value.ShouldBe("john.doe@example.com");
        user.Phone.Value.ShouldBe("+12345678901");
        user.BirthDate.Value.ShouldBe(birthDate);
        user.Avatar.ShouldNotBeNull();
        user.Avatar.Value.ShouldBe("https://example.com/avatar.png");
        user.GetDomainEvents().ShouldBeEmpty();
    }

    [Fact(DisplayName = "Update should update user and raise email changed event when email changes")]
    public void Update_Should_UpdateUserAndRaiseEmailChangedEvent_When_EmailChanges()
    {
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("old@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: null);
        var newBirthDate = UserTestClock.Today.AddYears(-35);

        user.Update(
            role: UserRole.Admin,
            name: UserName.Create("Jane Doe").Value,
            email: Email.Create("new@example.com").Value,
            phone: PhoneNumber.Create("+19876543210").Value,
            birthDate: BirthDate.Create(value: newBirthDate, today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/new-avatar.png").Value);

        user.Role.ShouldBe(UserRole.Admin);
        user.Name.Value.ShouldBe("Jane Doe");
        user.Email.Value.ShouldBe("new@example.com");
        user.Phone.Value.ShouldBe("+19876543210");
        user.BirthDate.Value.ShouldBe(newBirthDate);
        user.Avatar.ShouldNotBeNull();
        user.Avatar.Value.ShouldBe("https://example.com/new-avatar.png");

        var domainEvent = user.GetDomainEvents().ShouldHaveSingleItem();
        var emailChanged = domainEvent.ShouldBeOfType<UserEmailChanged>();
        emailChanged.UserId.ShouldBe(user.Id.Value);
        emailChanged.OldEmail.ShouldBe("old@example.com");
        emailChanged.NewEmail.ShouldBe("new@example.com");
    }

    [Fact(DisplayName = "Update should not raise email changed event when email is not changed")]
    public void Update_Should_NotRaiseEmailChangedEvent_When_EmailIsNotChanged()
    {
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("same@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);

        user.Update(
            role: UserRole.Moderator,
            name: UserName.Create("Jane Doe").Value,
            email: Email.Create("same@example.com").Value,
            phone: PhoneNumber.Create("+19876543210").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-40), today: UserTestClock.Today).Value,
            avatar: null);

        user.Email.Value.ShouldBe("same@example.com");
        user.Avatar.ShouldBeNull();
        user.GetDomainEvents().ShouldBeEmpty();
    }

    [Fact(DisplayName = "ClearDomainEvents should remove collected domain events when events exist")]
    public void ClearDomainEvents_Should_RemoveCollectedDomainEvents_When_EventsExist()
    {
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("old@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        user.Update(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("new@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);

        user.GetDomainEvents().ShouldNotBeEmpty();

        user.ClearDomainEvents();

        user.GetDomainEvents().ShouldBeEmpty();
    }
}
