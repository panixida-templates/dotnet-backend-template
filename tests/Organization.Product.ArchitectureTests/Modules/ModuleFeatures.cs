using System.Reflection;

using FluentValidation;

using PANiXiDA.Core.Application.Messaging.EventBus.Handlers;
using PANiXiDA.Core.Application.Messaging.Mediator.Handlers;
using PANiXiDA.Core.Application.Querying.Sorting;
using PANiXiDA.Core.Domain.AggregateRoots;
using PANiXiDA.Core.Domain.Entities;
using PANiXiDA.Core.Domain.Enumerations;
using PANiXiDA.Core.Domain.Identifiers;
using PANiXiDA.Core.Domain.ValueObjects;
using PANiXiDA.Core.Presentation.Http.Endpoints;

namespace Organization.Product.ArchitectureTests.Modules;

internal static class ModuleFeatures
{
    internal const string Domain = ".Domain";
    internal const string Application = ".Application";
    internal const string Infrastructure = ".Infrastructure";
    internal const string Presentation = ".Presentation";

    internal static string TestDirectory { get; } = Setting("TestDirectory");
    internal static string Configuration { get; } = Setting("BuildConfiguration");
    internal static Assembly[] Assemblies { get; } = [.. Discover()];

    internal static bool HasMultipleModules => Layer(Domain).Count() > 1;

    internal static bool HasDomainTypes => Types(Domain).Any(type =>
        type.IsAssignableTo(typeof(IEntity))
            || type.IsAssignableTo(typeof(IAggregateRoot))
            || type.IsAssignableTo(typeof(IStronglyTypedId))
            || type.IsAssignableTo(typeof(ValueObject))
            || IsEnumeration(type));

    internal static bool HasAggregates => Types(Domain).Any(type => type.IsAssignableTo(typeof(IAggregateRoot)));

    internal static bool HasEndpoints => Types(Presentation).Any(type => type.IsAssignableTo(typeof(IEndpoint)));

    internal static bool HasHandlers => Types(Application)
        .SelectMany(type => type.GetInterfaces())
        .Where(type => type.IsGenericType)
        .Select(type => type.GetGenericTypeDefinition())
        .Any(type => type == typeof(ICommandHandler<,>)
            || type == typeof(IQueryHandler<,>)
            || type == typeof(IEventHandler<>));

    internal static bool HasValidators => Types(Application).Any(type =>
        !type.IsAssignableTo(typeof(SortingParametersValidator))
            && type.GetInterfaces().Any(contract =>
                contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IValidator<>)));

    internal static bool ImplementsContractsFrom(string layer)
    {
        return Types(Infrastructure).Any(type =>
        {
            var name = type.Assembly.GetName().Name![..^Infrastructure.Length] + layer;
            return type.GetInterfaces().Any(contract => contract.Assembly.GetName().Name == name);
        });
    }

    internal static IEnumerable<Assembly> Layer(string suffix)
    {
        return Assemblies.Where(assembly => assembly.GetName().Name!.EndsWith(suffix, StringComparison.Ordinal));
    }

    private static IEnumerable<Type> Types(string suffix)
    {
        return Layer(suffix).SelectMany(assembly => assembly.GetTypes()).Where(type => !type.IsAbstract);
    }

    private static bool IsEnumeration(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(Enumeration<>))
            {
                return true;
            }
        }

        return false;
    }

    private static IEnumerable<Assembly> Discover()
    {
        var source = Path.GetFullPath("../../src", TestDirectory);

        return Directory.EnumerateFiles(source, "*.csproj", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(source, path)
                .Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj"))
            .Select(path => Assembly.Load(new AssemblyName(Path.GetFileNameWithoutExtension(path))));
    }

    private static string Setting(string key)
    {
        return typeof(ModuleFeatures).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == key).Value!;
    }
}
