using Organization.Product.Module.Application.Enumerations;

namespace Organization.Product.Module.Presentation.Features.Users.Read.GetList;

internal sealed record GetUsersListRequest(UserRole? Role = null);
