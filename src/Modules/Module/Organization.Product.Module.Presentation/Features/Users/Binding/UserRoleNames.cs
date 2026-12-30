using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Presentation.Features.Users.Binding;

internal static class UserRoleNames
{
    public static bool TryParse(string? value, out UserRole role)
    {
        return Enum.TryParse(value: value, ignoreCase: true, result: out role)
            && string.Equals(a: value, b: Enum.GetName(role), comparisonType: StringComparison.OrdinalIgnoreCase);
    }
}
