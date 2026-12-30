using Organization.Product.Module.Application.Users.Abstractions;
using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Application.Users.Read.GetDetails;
using Organization.Product.Module.Application.Users.Read.GetList;
using Organization.Product.Module.Infrastructure.Persistence.Core;
using Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read.DbModels;
using Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read.GetDetails;
using Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read.GetList;

namespace Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read;

public sealed class UsersReadRepository(ModuleReadDbContext dbContext) :
    EfReadRepository<ModuleReadDbContext, Guid, UserReadDbModel>(dbContext),
    IUsersReadRepository
{
    public Task<UserDetailsReadModel?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return GetByIdAsync<UserDetailsReadModel, UserDetailsReadModelMapper>(
            id,
            cancellationToken);
    }

    public Task<PaginationResult<UserListItemReadModel>> GetPagedListAsync(
        UsersFilter filterParameters,
        PaginationParameters paginationParameters,
        SortingParameters sortingParameters,
        CancellationToken cancellationToken)
    {
        var query = ApplyFilter(
            query: Query,
            filterParameters: filterParameters);

        return GetPagedResultAsync<UserListItemReadModel, UserListItemReadModelMapper, UserListItemReadModelSorting>(
            query: query,
            paginationParameters: paginationParameters,
            sortingParameters: sortingParameters,
            cancellationToken: cancellationToken);
    }

    private static IQueryable<UserReadDbModel> ApplyFilter(
        IQueryable<UserReadDbModel> query,
        UsersFilter filterParameters)
    {
        if (filterParameters.Role is { } role)
        {
            var name = role.ToString();
            query = query.Where(user => user.Role == name);
        }

        return query;
    }
}
