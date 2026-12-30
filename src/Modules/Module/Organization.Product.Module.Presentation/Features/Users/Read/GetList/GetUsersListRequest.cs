using System.Reflection;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Presentation.Features.Users.Binding;

namespace Organization.Product.Module.Presentation.Features.Users.Read.GetList;

internal sealed record GetUsersListRequest(UserRole? Role) : IEndpointParameterMetadataProvider
{
    public static ValueTask<GetUsersListRequest?> BindAsync(HttpContext context)
    {
        string? value = context.Request.Query[nameof(Role)];

        if (string.IsNullOrWhiteSpace(value))
        {
            return ValueTask.FromResult<GetUsersListRequest?>(new GetUsersListRequest(Role: null));
        }

        return ValueTask.FromResult(UserRoleNames.TryParse(value, out var role)
            ? new GetUsersListRequest(role)
            : null);
    }

    public static void PopulateMetadata(ParameterInfo parameter, EndpointBuilder builder)
    {
        builder.Metadata.Add(new RoleParameter());
    }

    private sealed class RoleParameter : IParameterBindingMetadata
    {
        public string Name => nameof(Role);
        public bool HasTryParse => true;
        public bool HasBindAsync => false;
        public bool IsOptional => true;

        public ParameterInfo ParameterInfo { get; } =
            typeof(GetUsersListRequest).GetConstructor([typeof(UserRole?)])!.GetParameters()[0];
    }
}
