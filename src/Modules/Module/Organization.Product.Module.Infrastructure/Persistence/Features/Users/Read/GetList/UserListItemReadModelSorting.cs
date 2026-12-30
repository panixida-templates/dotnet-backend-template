using Organization.Product.Module.Application.Users.Read.GetList;

namespace Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read.GetList;

internal sealed partial class UserListItemReadModelSorting : IReadModelSorting<UserListItemReadModel>
{
    public static SortingParameters DefaultSorting { get; } =
        SortingParameters.Ascending(nameof(UserListItemReadModel.Id));
}
