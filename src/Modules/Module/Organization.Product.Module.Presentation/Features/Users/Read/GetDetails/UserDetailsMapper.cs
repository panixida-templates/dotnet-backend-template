using Organization.Product.Module.Application.Users.Read.GetDetails;

using Riok.Mapperly.Abstractions;

namespace Organization.Product.Module.Presentation.Features.Users.Read.GetDetails;

[Mapper]
internal static partial class UserDetailsMapper
{
    internal static partial GetUserDetailsQuery ToQuery(Guid id);

    internal static partial UserDetailsResponse ToResponse(UserDetailsReadModel readModel);
}
