using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Infrastructure.Persistence.Features.Users.Read.DbModels;

public sealed class UserReadDbModel : AuditableReadDbModel<Guid>
{
    public required UserRole Role { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public DateOnly BirthDate { get; set; }
    public string? Avatar { get; set; }
}
