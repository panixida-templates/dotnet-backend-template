using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.MSBuild;

using Organization.Product.ArchitectureTests.Modules;

using HttpExtensions = PANiXiDA.Core.Presentation.Http.DependencyInjection.ServiceCollectionExtensions;

namespace Organization.Product.ArchitectureTests.Conventions;

public sealed class HttpPipelineTests
{
    private const string HostAssembly = "Organization.Product.Host";

    [Fact(DisplayName = "HTTP pipeline should be configured in Host when registered")]
    public async Task HttpPipeline_Should_BeConfiguredInHost_When_Registered()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var root = Path.GetFullPath("../..", ModuleFeatures.TestDirectory);
        var path = Directory.EnumerateFiles(root, "*.slnx").SingleOrDefault()
            ?? Directory.EnumerateFiles(root, "*.sln").Single();
        using var workspace = MSBuildWorkspace.Create();
        var solution = await workspace.OpenSolutionAsync(path, cancellationToken: cancellationToken);
        var production = ModuleFeatures.Assemblies.Select(assembly => assembly.GetName().Name).ToHashSet();
        var documents = solution.Projects
            .Where(project => project.AssemblyName != HostAssembly && production.Contains(project.AssemblyName))
            .SelectMany(project => project.Documents);
        var violations = new List<string>();

        foreach (var document in documents)
        {
            var model = await document.GetSemanticModelAsync(cancellationToken);
            if (model is null)
            {
                continue;
            }

            var syntax = await model.SyntaxTree.GetRootAsync(cancellationToken);
            foreach (var call in syntax.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                if (model.GetSymbolInfo(call, cancellationToken).Symbol is IMethodSymbol method
                    && method.Name is nameof(HttpExtensions.AddHttp) or nameof(HttpExtensions.UseHttp)
                    && method.ContainingType.ToDisplayString() == typeof(HttpExtensions).FullName)
                {
                    violations.Add($"{document.Name}: {call.Expression} must be called from Host.");
                }
            }
        }

        Assert.Empty(violations);
    }
}
