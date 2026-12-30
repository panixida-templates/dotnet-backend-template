using Organization.Product.Module.Application.Users.Common.Filters;

using Organization.Product.Module.Application.Users.Read.GetDetails;
using Organization.Product.Module.Application.Users.Read.GetList;

namespace Organization.Product.Module.Application.Users.Abstractions;

public interface IUsersReadRepository : IReadRepository<Guid>
{
    Task<UserDetailsReadModel?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<PaginationResult<UserListItemReadModel>> GetPagedListAsync(
        UsersFilter filterParameters,
        PaginationParameters paginationParameters,
        SortingParameters sortingParameters,
        CancellationToken cancellationToken);
}
