using System.Text.Json.Serialization;

using Organization.Product.Module.Application.Enumerations;
using Organization.Product.Module.Presentation.Features.Users.Binding;

namespace Organization.Product.Module.Presentation.Features.Users.Write.Create;

internal sealed record CreateUserRequest(
    [property: JsonConverter(typeof(UserRoleJsonConverter))] UserRole Role,
    string Name,
    string Email,
    string Phone,
    DateOnly BirthDate,
    string? Avatar);
