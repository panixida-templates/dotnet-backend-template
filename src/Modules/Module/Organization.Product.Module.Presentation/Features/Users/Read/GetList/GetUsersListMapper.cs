using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Application.Users.Read.GetList;

using Riok.Mapperly.Abstractions;

namespace Organization.Product.Module.Presentation.Features.Users.Read.GetList;

[Mapper(IncludedConstructors = MemberVisibility.All)]
internal static partial class GetUsersListMapper
{
    [MapPropertyFromSource(nameof(GetUsersListQuery.FilterParameters))]
    internal static partial GetUsersListQuery ToQuery(
        GetUsersListRequest request,
        PaginationParameters paginationParameters,
        SortingParameters sortingParameters);

    internal static partial PaginationResult<UserListItemResponse> ToResponse(
        PaginationResult<UserListItemReadModel> pagedResult);

    private static partial UsersFilter ToFilter(GetUsersListRequest request);
}
