namespace Organization.Product.Module.Presentation.Features.Users.Read.GetDetails;

internal sealed record UserDetailsResponse(
    Guid Id,
    string Name,
    string Email,
    string Phone,
    DateOnly BirthDate,
    string? Avatar);
