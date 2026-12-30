using Organization.Product.Module.Application.Enumerations;

using Organization.Product.Module.Application.Users.Abstractions;
using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Application.Users.Read.GetList;

namespace Organization.Product.Module.UnitTests.Application.Users.Read.GetList;

public sealed class GetUsersListHandlerTests
{
    [Fact(DisplayName = "HandleAsync should return paged list from repository when query is valid")]
    public async Task HandleAsync_Should_ReturnPagedListFromRepository_When_QueryIsValid()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var filterParameters = new UsersFilter(Role: UserRole.Admin);
        var paginationParameters = new PaginationParameters(PageNumber: 2, PageSize: 10);
        var sortingParameters = SortingParameters.Descending("Name");
        var items = new[]
        {
            new UserListItemReadModel(
                Id: Guid.NewGuid(),
                Name: "John Doe",
                Email: "john@example.com",
                Phone: "+12345678901",
                BirthDate: new DateOnly(1990, 1, 1),
                Avatar: null)
        };
        var pagedResult = PaginationResult<UserListItemReadModel>.Create(
            items,
            paginationParameters.PageNumber,
            paginationParameters.PageSize,
            totalCount: 25);
        var usersReadRepository = Substitute.For<IUsersReadRepository>();
        usersReadRepository
            .GetPagedListAsync(
                filterParameters,
                paginationParameters,
                sortingParameters,
                cancellationToken)
            .Returns(Task.FromResult(pagedResult));
        var handler = new GetUsersListHandler(usersReadRepository);
        var query = new GetUsersListQuery(
            FilterParameters: filterParameters,
            PaginationParameters: paginationParameters,
            SortingParameters: sortingParameters);

        var result = await handler.HandleAsync(query, cancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(pagedResult);
        filterParameters.Role.ShouldBe(UserRole.Admin);
        result.Value.Items.ShouldBe(items);
        var item = result.Value.Items.ShouldHaveSingleItem();
        item.Id.ShouldBe(items[0].Id);
        item.Name.ShouldBe("John Doe");
        item.Email.ShouldBe("john@example.com");
        item.Phone.ShouldBe("+12345678901");
        item.BirthDate.ShouldBe(new DateOnly(1990, 1, 1));
        item.Avatar.ShouldBeNull();
        result.Value.TotalCount.ShouldBe(25);
        _ = usersReadRepository.Received(1).GetPagedListAsync(
            filterParameters,
            paginationParameters,
            sortingParameters,
            cancellationToken);
    }
}
