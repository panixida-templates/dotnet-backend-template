using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;

namespace Organization.Product.Module.Application.Users.Write.Update;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(command => command.Id)
            .MustBeValidDomainValue(UserId.Create);

        RuleFor(command => command.Role)
            .MustBeValidDomainValue(UserRole.Create);

        RuleFor(command => command.Name)
            .MustBeValidDomainValue(UserName.Create);

        RuleFor(command => command.Email)
            .MustBeValidDomainValue(Email.Create);

        RuleFor(command => command.Phone)
            .MustBeValidDomainValue(PhoneNumber.Create);

        RuleFor(command => command.BirthDate)
            .MustBeValidDomainValue(value => BirthDate.Create(
                value: value,
                today: DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)));

        RuleFor(command => command.Avatar)
            .MustBeValidDomainValue(Avatar.Create);
    }
}
