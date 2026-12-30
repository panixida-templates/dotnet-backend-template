using PANiXiDA.Core.Application.Querying.Pagination;
using PANiXiDA.Core.Application.Querying.Sorting;
using PANiXiDA.Core.ArchitectureTests.Application;
using PANiXiDA.Core.ArchitectureTests.DependencyInjection;
using PANiXiDA.Core.ArchitectureTests.Domain;
using PANiXiDA.Core.ArchitectureTests.EntityFrameworkCore;
using PANiXiDA.Core.ArchitectureTests.Presentation.Http;
using PANiXiDA.Core.ArchitectureTests.TestConventions;
using PANiXiDA.Core.ArchitectureTests.Validation;

using static Organization.Product.ArchitectureTests.Modules.ModuleFeatures;

namespace Organization.Product.ArchitectureTests.Modules;

public sealed class ModuleArchitectureTests
{
    private static readonly Lazy<ArchitectureSuite> s_architecture = new(() =>
        ArchitectureSuite.Discover(TestDirectory, AppContext.BaseDirectory, string.Empty, string.Empty, Configuration));

    private static readonly Lazy<TestConventionsSuite> s_tests = new(() =>
        TestConventionsSuite.Discover(TestDirectory));

    public static TheoryData<ArchitectureRule> Rules => new(
        Enum.GetValues<ArchitectureRule>()
            .Where(rule => rule != ArchitectureRule.ModuleIsolation || HasMultipleModules));

    [Theory(DisplayName = "Module should satisfy each applicable architecture rule when built")]
    [MemberData(nameof(Rules))]
    public void Module_Should_SatisfyEachApplicableArchitectureRule_When_Built(ArchitectureRule rule)
    {
        var applied = s_architecture.Value.Validate(rule);

        Assert.True(applied);
    }

    [Fact(DisplayName = "Domain should have identifier owners and matching tests when types are declared")]
    public void Domain_Should_HaveIdentifierOwnersAndMatchingTests_When_TypesAreDeclared()
    {
        var modules = DomainModules.Discover(TestDirectory);

        modules.ValidateIdentifierOwners();
        if (HasDomainTypes)
        {
            var tests = modules.ReadTests();

            Assert.Multiple(tests.ValidateTestFiles, tests.ValidateTestMethods);
        }
    }

    [Fact(DisplayName = "Application should validate query parameters and have tests when features are declared")]
    public void Application_Should_ValidateQueryParametersAndHaveTests_When_FeaturesAreDeclared()
    {
        var application = ApplicationSuite.Discover(typeof(ModuleArchitectureTests).Assembly);

        application.ValidateQueryValidators(typeof(PaginationParameters));
        application.ValidateQueryValidators(typeof(SortingParameters));

        if (HasValidators)
        {
            s_tests.Value.ValidateValidatorFiles();
        }

        if (HasHandlers)
        {
            Assert.Multiple(s_tests.Value.ValidateHandlerFiles, s_tests.Value.ValidateHandlerMethods);
        }
    }

    [Fact(DisplayName = "Persistence should have matching registrations and models when configured")]
    public void Persistence_Should_HaveMatchingRegistrationsAndModels_When_Configured()
    {
        var persistence = EntityFrameworkSuite.Discover(TestDirectory, new EntityFrameworkOptions());

        persistence.ValidateDatabaseContexts();
        persistence.ValidateReadDatabaseSchema();
        persistence.ValidateDefaultSorting();

        if (HasAggregates)
        {
            Assert.Multiple(
                persistence.ValidateAggregateConfigurations,
                persistence.ValidateAggregateRepositories,
                persistence.ValidateAggregateReadPersistence);
        }
    }

    [Fact(DisplayName = "Infrastructure should register implementations and have tests when contracts are implemented")]
    public void Infrastructure_Should_RegisterImplementationsAndHaveTests_When_ContractsAreImplemented()
    {
        var implementsApplication = ImplementsContractsFrom(Application);

        if (implementsApplication || ImplementsContractsFrom(Domain))
        {
            DependencyInjectionSuite.Discover(TestDirectory, new DependencyInjectionOptions()).ValidateRegistrations();
        }

        if (implementsApplication)
        {
            Assert.Multiple(s_tests.Value.ValidateIntegrationFiles, s_tests.Value.ValidateIntegrationMethods);
        }
    }

    [Fact(DisplayName = "Presentation should have endpoint groups and unique mappings when features are declared")]
    public async Task Presentation_Should_HaveEndpointGroupsAndUniqueMappings_When_FeaturesAreDeclared()
    {
        var http = PresentationHttpSuite.Discover(TestDirectory);

        if (HasAggregates)
        {
            http.ValidateEndpointGroups();
        }

        if (HasEndpoints)
        {
            s_tests.Value.ValidateEndpointFiles();
            await Assert.MultipleAsync(
                http.ValidateEndpointNamesAsync,
                http.ValidateEndpointRoutesAsync,
                http.ValidateGroupAuthorizationAsync);
        }
    }
}
