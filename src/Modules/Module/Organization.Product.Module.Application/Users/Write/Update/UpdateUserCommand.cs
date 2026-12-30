using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Application.Users.Write.Update;

public sealed record UpdateUserCommand(
    Guid Id,
    UserRole Role,
    string Name,
    string Email,
    string Phone,
    DateOnly BirthDate,
    string? Avatar) : ICommand<Result>;
