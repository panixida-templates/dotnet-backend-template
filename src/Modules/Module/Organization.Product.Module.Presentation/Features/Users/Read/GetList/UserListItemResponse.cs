namespace Organization.Product.Module.Presentation.Features.Users.Read.GetList;

internal sealed record UserListItemResponse(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    DateOnly BirthDate,
    string? Avatar);
