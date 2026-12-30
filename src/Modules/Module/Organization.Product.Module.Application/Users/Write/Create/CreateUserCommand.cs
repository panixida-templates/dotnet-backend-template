using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Application.Users.Write.Create;

public sealed record CreateUserCommand(
    UserRole Role,
    string Name,
    string Email,
    string Phone,
    DateOnly BirthDate,
    string? Avatar) : ICommand<Result<Guid>>;
