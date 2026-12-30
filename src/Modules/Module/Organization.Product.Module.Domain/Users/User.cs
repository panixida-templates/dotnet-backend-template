using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.Events;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.Domain.Users;

public sealed class User : AggregateRoot<UserId>
{
    private User(
        UserId id,
        UserRole role,
        UserName name,
        Email email,
        PhoneNumber phone,
        BirthDate birthDate,
        Avatar? avatar)
        : base(id)
    {
        Role = role;
        Name = name;
        Email = email;
        Phone = phone;
        BirthDate = birthDate;
        Avatar = avatar;
    }

    public UserRole Role { get; private set; }
    public UserName Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber Phone { get; private set; }
    public BirthDate BirthDate { get; private set; }
    public Avatar? Avatar { get; private set; }

    public static User Create(
        UserRole role,
        UserName name,
        Email email,
        PhoneNumber phone,
        BirthDate birthDate,
        Avatar? avatar)
    {
        return new User(
            id: UserId.New(),
            role: role,
            name: name,
            email: email,
            phone: phone,
            birthDate: birthDate,
            avatar: avatar);
    }

    public void Update(
        UserRole role,
        UserName name,
        Email email,
        PhoneNumber phone,
        BirthDate birthDate,
        Avatar? avatar)
    {
        Role = role;
        Name = name;
        Phone = phone;
        BirthDate = birthDate;
        Avatar = avatar;

        ChangeEmail(email);
    }

    private void ChangeEmail(Email email)
    {
        if (Email == email)
        {
            return;
        }

        var oldEmail = Email;
        Email = email;

        AddDomainEvent(
            new UserEmailChanged(
                UserId: Id.Value,
                OldEmail: oldEmail.Value,
                NewEmail: Email.Value));
    }
}
