using Microsoft.Extensions.DependencyInjection;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Application.Users.Abstractions;
using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Infrastructure.Persistence.Core;

namespace Organization.Product.Module.IntegrationTests.Infrastructure.Persistence.Features
    .Users.Read;

public sealed class UsersReadRepositoryTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    [Fact(DisplayName = "GetByIdAsync should return user details when user exists")]
    public async Task GetByIdAsync_Should_ReturnUserDetails_When_UserExists()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var birthDate = DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-35);
        var user = UserFactory.Create(
            role: "Admin",
            name: "John Doe",
            email: "john@example.com",
            phone: "+12345678901",
            birthDate: birthDate,
            avatar: "https://example.com/avatar.png").Value;
        await AddUsersAsync([user], cancellationToken);

        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();

        var readModel = await repository.GetByIdAsync(user.Id.Value, cancellationToken);

        readModel.ShouldNotBeNull();
        readModel.Id.ShouldBe(user.Id.Value);
        readModel.Name.ShouldBe("John Doe");
        readModel.Email.ShouldBe("john@example.com");
        readModel.Phone.ShouldBe("+12345678901");
        readModel.BirthDate.ShouldBe(birthDate);
        readModel.Avatar.ShouldBe("https://example.com/avatar.png");
    }

    [Fact(DisplayName = "GetPagedListAsync should filter and sort users when role filter is provided")]
    public async Task GetPagedListAsync_Should_FilterAndSortUsers_When_RoleFilterIsProvided()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var firstAdmin = UserFactory.Create(
            role: "Admin",
            name: "Charlie Admin",
            email: "charlie@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var secondAdmin = UserFactory.Create(
            role: "Admin",
            name: "Alice Admin",
            email: "alice@example.com",
            phone: "+12345678902",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var regularUser = UserFactory.Create(
            role: "User",
            name: "Bob User",
            email: "bob@example.com",
            phone: "+12345678903",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        await AddUsersAsync([firstAdmin, secondAdmin, regularUser], cancellationToken);

        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();
        var filterParameters = new UsersFilter(Role: UserRole.Admin);
        var paginationParameters = new PaginationParameters(PageNumber: 1, PageSize: 10);
        var sortingParameters = SortingParameters.Ascending("Name");

        var result = await repository.GetPagedListAsync(
            filterParameters,
            paginationParameters,
            sortingParameters,
            cancellationToken);

        result.TotalCount.ShouldBe(2);
        result.Items.Select(item => item.Name).ShouldBe(["Alice Admin", "Charlie Admin"]);
        result.Items.ShouldAllBe(item => item.Email.EndsWith("@example.com"));
    }

    [Fact(DisplayName = "GetPagedListAsync should return requested page when users exist")]
    public async Task GetPagedListAsync_Should_ReturnRequestedPage_When_UsersExist()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var firstUser = UserFactory.Create(
            role: "User",
            name: "Alice User",
            email: "alice@example.com",
            phone: "+12345678901",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var secondUser = UserFactory.Create(
            role: "User",
            name: "Bob User",
            email: "bob@example.com",
            phone: "+12345678902",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        var thirdUser = UserFactory.Create(
            role: "User",
            name: "Charlie User",
            email: "charlie@example.com",
            phone: "+12345678903",
            birthDate: DateOnly.FromDateTime(TimeProvider.System.GetUtcNow().UtcDateTime).AddYears(-30),
            avatar: "https://example.com/avatar.png").Value;
        await AddUsersAsync([firstUser, secondUser, thirdUser], cancellationToken);

        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();
        var filterParameters = new UsersFilter(Role: null);
        var paginationParameters = new PaginationParameters(PageNumber: 2, PageSize: 1);
        var sortingParameters = SortingParameters.Ascending("Name");

        var result = await repository.GetPagedListAsync(
            filterParameters,
            paginationParameters,
            sortingParameters,
            cancellationToken);

        result.PageNumber.ShouldBe(2);
        result.PageSize.ShouldBe(1);
        result.TotalCount.ShouldBe(3);
        result.TotalPages.ShouldBe(3);
        result.Items.ShouldHaveSingleItem().Name.ShouldBe("Bob User");
    }

    [Fact(DisplayName = "ExistsByIdAsync should find the user when the user is persisted")]
    public async Task ExistsByIdAsync_Should_FindUser_When_TheUserIsPersisted()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = UserFactory.Create(
            role: "User",
            name: "Jane Doe",
            email: "jane@example.com",
            phone: "+12345678901",
            birthDate: new DateOnly(year: 1990, month: 1, day: 1),
            avatar: null).Value;
        await AddUsersAsync([user], cancellationToken);
        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();

        var exists = await repository.ExistsByIdAsync(user.Id.Value, cancellationToken);

        exists.ShouldBeTrue();
    }

    [Fact(DisplayName = "AnyAsync should return false when no users exist")]
    public async Task AnyAsync_Should_ReturnFalse_When_NoUsersExist()
    {
        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();

        var any = await repository.AnyAsync(TestContext.Current.CancellationToken);

        any.ShouldBeFalse();
    }

    private async Task AddUsersAsync(
        User[] users,
        CancellationToken cancellationToken)
    {
        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
            typeof(ModuleWriteDbContext));

        await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                foreach (var user in users)
                {
                    repository.Add(user);
                }

                await unitOfWork.SaveChangesAsync(ct);
            },
            cancellationToken);
    }
}
