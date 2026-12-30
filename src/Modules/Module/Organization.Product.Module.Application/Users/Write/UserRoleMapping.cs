using Organization.Product.Module.Application.Enumerations;

using DomainUserRole = Organization.Product.Module.Domain.Users.Enumerations.UserRole;

namespace Organization.Product.Module.Application.Users.Write;

internal static class UserRoleMapping
{
    internal static Result<DomainUserRole> ToDomainResult(this UserRole role)
    {
        return Enum.IsDefined(role)
            ? Result.Success(role.ToDomain())
            : Result.Failure<DomainUserRole>(
                Error.Validation($"User role '{role}' is invalid.")
                    .WithField(nameof(UserRole)));
    }
}
