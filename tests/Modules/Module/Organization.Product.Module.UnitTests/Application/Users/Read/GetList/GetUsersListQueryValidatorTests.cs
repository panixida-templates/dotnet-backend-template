using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Application.Users.Read.GetList;

namespace Organization.Product.Module.UnitTests.Application.Users.Read.GetList;

public sealed class GetUsersListQueryValidatorTests
{
    [Fact(DisplayName = "Validate should reject request when paging and sorting are invalid")]
    public void Validate_Should_RejectRequest_When_PagingAndSortingAreInvalid()
    {
        var validator = new GetUsersListQueryValidator();
        var request = new GetUsersListQuery(
            FilterParameters: new UsersFilter(Role: null),
            PaginationParameters: new PaginationParameters(PageNumber: 1, PageSize: 201),
            SortingParameters: SortingParameters.Ascending("Missing"));

        var result = validator.Validate(request);

        result.Errors.ShouldContain(error => error.PropertyName == "PaginationParameters.PageSize");
        result.Errors.ShouldContain(error =>
            error.PropertyName.StartsWith("SortingParameters.", StringComparison.Ordinal));
    }
}
