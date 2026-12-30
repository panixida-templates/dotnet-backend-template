using Organization.Product.Module.Application.Users.Write.Delete;

using Riok.Mapperly.Abstractions;

namespace Organization.Product.Module.Presentation.Features.Users.Write.Delete;

[Mapper]
internal static partial class DeleteUserMapper
{
    internal static partial DeleteUserCommand ToCommand(Guid id);
}
