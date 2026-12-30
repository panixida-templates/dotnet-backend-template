using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Organization.Product.Module.Domain.Users;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Enumerations;
using Organization.Product.Module.Domain.Users.ValueObjects;
using Organization.Product.Module.Infrastructure.Persistence.Core;
using Organization.Product.Testing.Users;

namespace Organization.Product.Module.IntegrationTests.Infrastructure.Persistence.Features
    .Users.Write;

public sealed class UsersRepositoryTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    [Fact(DisplayName = "Add should persist user when transaction is committed")]
    public async Task Add_Should_PersistUser_When_TransactionIsCommitted()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var birthDate = UserTestClock.Today.AddYears(-35);
        var user = User.Create(
            role: UserRole.Admin,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: birthDate, today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);

        await AddUserAsync(user, cancellationToken);

        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var persistedUser = await repository.GetByIdAsync(user.Id, cancellationToken);

        persistedUser.ShouldNotBeNull();
        persistedUser.Id.ShouldBe(user.Id);
        persistedUser.Role.ShouldBe(UserRole.Admin);
        persistedUser.Name.Value.ShouldBe("John Doe");
        persistedUser.Email.Value.ShouldBe("john@example.com");
        persistedUser.Phone.Value.ShouldBe("+12345678901");
        persistedUser.BirthDate.Value.ShouldBe(birthDate);
        persistedUser.Avatar.ShouldNotBeNull();
        persistedUser.Avatar.Value.ShouldBe("https://example.com/avatar.png");
    }

    [Fact(DisplayName = "Update should persist user changes when transaction is committed")]
    public async Task Update_Should_PersistUserChanges_When_TransactionIsCommitted()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("old@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var updatedBirthDate = UserTestClock.Today.AddYears(-40);
        await AddUserAsync(user, cancellationToken);

        await using (var scope = Fixture.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
                typeof(ModuleWriteDbContext));
            var persistedUser = await repository.GetByIdAsync(user.Id, cancellationToken);
            persistedUser.ShouldNotBeNull();

            persistedUser.Update(
                role: UserRole.Moderator,
                name: UserName.Create("Jane Doe").Value,
                email: Email.Create("new@example.com").Value,
                phone: PhoneNumber.Create("+19876543210").Value,
                birthDate: BirthDate.Create(value: updatedBirthDate, today: UserTestClock.Today).Value,
                avatar: null);

            await unitOfWork.ExecuteInTransactionAsync(
                ct =>
                {
                    repository.Update(persistedUser);
                    return unitOfWork.SaveChangesAsync(ct);
                },
                cancellationToken);
        }

        await using var verificationScope = Fixture.CreateScope();
        var verificationRepository = verificationScope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var updatedUser = await verificationRepository.GetByIdAsync(user.Id, cancellationToken);

        updatedUser.ShouldNotBeNull();
        updatedUser.Role.ShouldBe(UserRole.Moderator);
        updatedUser.Name.Value.ShouldBe("Jane Doe");
        updatedUser.Email.Value.ShouldBe("new@example.com");
        updatedUser.Phone.Value.ShouldBe("+19876543210");
        updatedUser.BirthDate.Value.ShouldBe(updatedBirthDate);
        updatedUser.Avatar.ShouldBeNull();
    }

    [Fact(DisplayName = "Delete should remove user when transaction is committed")]
    public async Task Delete_Should_RemoveUser_When_TransactionIsCommitted()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var user = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("john.doe@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        await AddUserAsync(user, cancellationToken);

        await using (var scope = Fixture.CreateScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
                typeof(ModuleWriteDbContext));
            var persistedUser = await repository.GetByIdAsync(user.Id, cancellationToken);
            persistedUser.ShouldNotBeNull();

            await unitOfWork.ExecuteInTransactionAsync(
                ct =>
                {
                    repository.Delete(persistedUser);
                    return unitOfWork.SaveChangesAsync(ct);
                },
                cancellationToken);
        }

        await using var verificationScope = Fixture.CreateScope();
        var verificationRepository = verificationScope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var deletedUser = await verificationRepository.GetByIdAsync(user.Id, cancellationToken);

        deletedUser.ShouldBeNull();
    }

    [Fact(DisplayName = "Add should throw DbUpdateException when email is duplicated")]
    public async Task Add_Should_ThrowDbUpdateException_When_EmailIsDuplicated()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var firstUser = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("same@example.com").Value,
            phone: PhoneNumber.Create("+12345678901").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        var secondUser = User.Create(
            role: UserRole.User,
            name: UserName.Create("John Doe").Value,
            email: Email.Create("same@example.com").Value,
            phone: PhoneNumber.Create("+12345678902").Value,
            birthDate: BirthDate.Create(value: UserTestClock.Today.AddYears(-30), today: UserTestClock.Today).Value,
            avatar: Avatar.Create("https://example.com/avatar.png").Value);
        await AddUserAsync(firstUser, cancellationToken);

        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
            typeof(ModuleWriteDbContext));

        var exception = await Should.ThrowAsync<DbUpdateException>(
            () => unitOfWork.ExecuteInTransactionAsync(
                ct =>
                {
                    repository.Add(secondUser);
                    return unitOfWork.SaveChangesAsync(ct);
                },
                cancellationToken));

        exception.InnerException.ShouldNotBeNull();
    }

    private async Task AddUserAsync(
        User user,
        CancellationToken cancellationToken)
    {
        await using var scope = Fixture.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
            typeof(ModuleWriteDbContext));

        await unitOfWork.ExecuteInTransactionAsync(
            ct =>
            {
                repository.Add(user);
                return unitOfWork.SaveChangesAsync(ct);
            },
            cancellationToken);
    }
}
