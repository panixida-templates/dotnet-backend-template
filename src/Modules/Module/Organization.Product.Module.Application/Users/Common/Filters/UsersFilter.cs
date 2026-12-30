using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Application.Users.Common.Filters;

public sealed record UsersFilter(
    UserRole? Role) : IFilter;
