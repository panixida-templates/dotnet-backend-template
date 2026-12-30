using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.Domain.Users;

public static class UserFactory
{
    public static Result<User> Create(
        string role,
        string name,
        string email,
        string phone,
        DateOnly birthDate,
        string? avatar)
    {
        return CreateOrUpdate(
            user: null,
            role: role,
            name: name,
            email: email,
            phone: phone,
            birthDate: birthDate,
            avatar: avatar);
    }

    public static Result Update(
        this User user,
        string role,
        string name,
        string email,
        string phone,
        DateOnly birthDate,
        string? avatar)
    {
        return CreateOrUpdate(
            user: user,
            role: role,
            name: name,
            email: email,
            phone: phone,
            birthDate: birthDate,
            avatar: avatar);
    }

    private static Result<User> CreateOrUpdate(
        User? user,
        string role,
        string name,
        string email,
        string phone,
        DateOnly birthDate,
        string? avatar)
    {
        var roleResult = UserRole.Create(role);
        var nameResult = UserName.Create(name);
        var emailResult = Email.Create(email);
        var phoneResult = PhoneNumber.Create(phone);
        var birthDateResult = BirthDate.Create(birthDate);
        var avatarResult = Avatar.Create(avatar);

        var validationResult = Result.Combine(
            roleResult,
            nameResult,
            emailResult,
            phoneResult,
            birthDateResult,
            avatarResult);

        if (validationResult.IsFailure)
        {
            return Result.Failure<User>(validationResult.Errors);
        }

        if (user is null)
        {
            user = User.Create(
                role: roleResult.Value,
                name: nameResult.Value,
                email: emailResult.Value,
                phone: phoneResult.Value,
                birthDate: birthDateResult.Value,
                avatar: avatarResult.Value);
        }
        else
        {
            user.Update(
                role: roleResult.Value,
                name: nameResult.Value,
                email: emailResult.Value,
                phone: phoneResult.Value,
                birthDate: birthDateResult.Value,
                avatar: avatarResult.Value);
        }

        return Result.Success(user);
    }
}
