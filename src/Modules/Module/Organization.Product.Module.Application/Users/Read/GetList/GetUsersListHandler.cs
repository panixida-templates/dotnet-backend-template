using Organization.Product.Module.Application.Users.Abstractions;

namespace Organization.Product.Module.Application.Users.Read.GetList;

public sealed class GetUsersListHandler(IUsersReadRepository usersReadRepository)
    : IQueryHandler<GetUsersListQuery, Result<PaginationResult<UserListItemReadModel>>>
{
    public async Task<Result<PaginationResult<UserListItemReadModel>>> HandleAsync(
        GetUsersListQuery query,
        CancellationToken cancellationToken)
    {
        var users = await usersReadRepository.GetPagedListAsync(
            filterParameters: query.FilterParameters,
            paginationParameters: query.PaginationParameters,
            sortingParameters: query.SortingParameters,
            cancellationToken: cancellationToken);

        return Result.Success(users);
    }
}
