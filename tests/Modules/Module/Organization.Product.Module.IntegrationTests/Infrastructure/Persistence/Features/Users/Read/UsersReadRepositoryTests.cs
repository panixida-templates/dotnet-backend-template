using Microsoft.Extensions.DependencyInjection;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Application.Users.Abstractions;
using Organization.Product.Module.Application.Users.Common.Filters;
using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Module.Infrastructure.Persistence.Core;
using Organization.Product.Testing.Users;

using DomainUserRole = Organization.Product.Module.Domain.Users.Enumerations.UserRole;

namespace Organization.Product.Module.IntegrationTests.Infrastructure.Persistence.Features
    .Users.Read;

public sealed class UsersReadRepositoryTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    [Fact(DisplayName = "GetByIdAsync should return user details when user exists")]
    public async Task GetByIdAsync_Should_ReturnUserDetails_When_UserExists()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var birthDate = UserTestClock.Today.AddYears(-35);
        var user = User.Create(
            role: DomainUserRole.Admin,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: birthDate, today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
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
        var firstAdmin = User.Create(
            role: DomainUserRole.Admin,
            name: UserName.Create("Charlie Admin").Value,
            email: Email.Create("charlie@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var secondAdmin = User.Create(
            role: DomainUserRole.Admin,
            name: UserName.Create("Alice Admin").Value,
            email: Email.Create("alice@example.com").Value,
            phone: PhoneNumber.Create("+12345678902").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var regularUser = User.Create(
            role: DomainUserRole.User,
            name: UserName.Create("Bob User").Value,
            email: Email.Create("bob@example.com").Value,
            phone: PhoneNumber.Create("+12345678903").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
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
        var firstUser = User.Create(
            role: DomainUserRole.User,
            name: UserName.Create("Alice User").Value,
            email: Email.Create("alice@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var secondUser = User.Create(
            role: DomainUserRole.User,
            name: UserName.Create("Bob User").Value,
            email: Email.Create("bob@example.com").Value,
            phone: PhoneNumber.Create("+12345678902").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var thirdUser = User.Create(
            role: DomainUserRole.User,
            name: UserName.Create("Charlie User").Value,
            email: Email.Create("charlie@example.com").Value,
            phone: PhoneNumber.Create("+12345678903").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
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
        var user = User.Create(
            role: DomainUserRole.User,
            name: UserName.Create("Jane Doe").Value,
            email: Email.Create("jane@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: null);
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
