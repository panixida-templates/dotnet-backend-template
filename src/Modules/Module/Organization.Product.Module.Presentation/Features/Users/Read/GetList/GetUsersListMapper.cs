using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Application.Users.Read.GetList;

using Riok.Mapperly.Abstractions;

namespace Organization.Product.Module.Presentation.Features.Users.Read.GetList;

[Mapper(IncludedConstructors = MemberVisibility.All)]
internal static partial class GetUsersListMapper
{
    internal static GetUsersListQuery ToQuery(
        GetUsersListRequest request,
        PaginationParameters paginationParameters,
        SortingParameters sortingParameters)
    {
        return new GetUsersListQuery(
            FilterParameters: new UsersFilter(ParseRole(request.Role)),
            PaginationParameters: paginationParameters,
            SortingParameters: sortingParameters);
    }

    internal static partial PaginationResult<UserListItemResponse> ToResponse(
        PaginationResult<UserListItemReadModel> pagedResult);

    private static UserRole? ParseRole(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return Enum.TryParse<UserRole>(value: value, ignoreCase: true, result: out var role)
            && role.ToString().Equals(value, StringComparison.OrdinalIgnoreCase)
                ? role
                : default(UserRole);
    }
}
