using Organization.Product.Module.Application.Users.Common.Filters;

namespace Organization.Product.Module.Application.Users.Read.GetList;

public sealed record GetUsersListQuery(
    UsersFilter FilterParameters,
    PaginationParameters PaginationParameters,
    SortingParameters SortingParameters)
    : IQuery<Result<PaginationResult<UserListItemReadModel>>>;
