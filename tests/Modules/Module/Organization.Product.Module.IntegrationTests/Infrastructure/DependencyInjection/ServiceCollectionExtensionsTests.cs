using Microsoft.Extensions.DependencyInjection;

using Organization.Product.Module.Application.Users.Abstractions;
using Organization.Product.Module.Domain.Users.Abstractions;
using Organization.Product.Module.Infrastructure.Persistence.Core;

namespace Organization.Product.Module.IntegrationTests.Infrastructure.DependencyInjection;

public sealed class ServiceCollectionExtensionsTests(IntegrationTestFixture fixture)
    : IntegrationTestBase(fixture)
{
    [Fact(DisplayName = "AddInfrastructure should resolve persistence services when configuration is valid")]
    public async Task AddInfrastructure_Should_ResolvePersistenceServices_When_ConfigurationIsValid()
    {
        await using var scope = Fixture.CreateScope();

        var writeDbContext = scope.ServiceProvider.GetRequiredService<ModuleWriteDbContext>();
        var readDbContext = scope.ServiceProvider.GetRequiredService<ModuleReadDbContext>();
        var usersRepository = scope.ServiceProvider.GetRequiredService<IUsersRepository>();
        var usersReadRepository = scope.ServiceProvider.GetRequiredService<IUsersReadRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredKeyedService<IUnitOfWork>(
            typeof(ModuleWriteDbContext));

        writeDbContext.ShouldNotBeNull();
        readDbContext.ShouldNotBeNull();
        usersRepository.ShouldNotBeNull();
        usersReadRepository.ShouldNotBeNull();
        unitOfWork.ShouldNotBeNull();
    }
}
