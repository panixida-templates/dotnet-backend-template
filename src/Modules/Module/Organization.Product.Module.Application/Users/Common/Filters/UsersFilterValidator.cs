namespace Organization.Product.Module.Application.Users.Common.Filters;

public sealed class UsersFilterValidator : AbstractValidator<UsersFilter>
{
    public UsersFilterValidator()
    {
        RuleFor(filter => filter.Role)
            .IsInEnum();
    }
}
