using Organization.Product.Module.Application.Users.Common.Filters;

namespace Organization.Product.Module.Application.Users.Read.GetList;

public sealed class GetUsersListQueryValidator : AbstractValidator<GetUsersListQuery>
{
    public GetUsersListQueryValidator()
    {
        RuleFor(query => query.FilterParameters)
            .NotNull()
            .SetValidator(new UsersFilterValidator());

        RuleFor(query => query.PaginationParameters)
            .NotNull()
            .SetValidator(new PaginationParametersValidator());

        RuleFor(query => query.SortingParameters)
            .NotNull()
            .SetValidator(new UserListItemReadModelSortingValidator());
    }
}
