using System.Runtime.CompilerServices;

using static Organization.Product.ArchitectureTests.Modules.ModuleFeatures;

namespace Organization.Product.ArchitectureTests.Conventions;

public sealed class FeatureVisibilityTests
{
    private const string Persistence = ".Persistence.Features.";
    private const string Features = ".Features.";
    private const string Mapper = "Mapper";

    [Theory(DisplayName = "Feature classes should expose the intended visibility when declared")]
    [InlineData(Application, "", "Handler", true)]
    [InlineData(Application, "", "Command", true)]
    [InlineData(Application, "", "Query", true)]
    [InlineData(Application, "", "ReadModel", true)]
    [InlineData(Domain, ".ValueObjects.", "", true)]
    [InlineData(Domain, ".Policies.", "", true)]
    [InlineData(Domain, ".Specifications.", "", true)]
    [InlineData(Infrastructure, Persistence, "Repository", true)]
    [InlineData(Infrastructure, Persistence, "ReadDbModel", true)]
    [InlineData(Infrastructure, Persistence, Mapper, false)]
    [InlineData(Presentation, Features, "Endpoint", false)]
    [InlineData(Presentation, Features, "Request", false)]
    [InlineData(Presentation, Features, "Response", false)]
    [InlineData(Presentation, Features, Mapper, false)]
    public void FeatureClasses_Should_ExposeIntendedVisibility_When_Declared(
        string layer,
        string segment,
        string suffix,
        bool requirePublic)
    {
        var classes = Layer(layer).SelectMany(assembly => assembly.GetTypes())
            .Where(type => type.IsClass && !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false))
            .Where(type => (type.Namespace + ".").Contains(segment, StringComparison.Ordinal))
            .Where(type => type.Name.Split('`')[0].EndsWith(suffix, StringComparison.Ordinal));

        Assert.All(
            classes,
            type => Assert.True(
                requirePublic ? type.IsPublic || type.IsNestedPublic : type.IsNotPublic || type.IsNestedAssembly,
                type.FullName));
    }
}
