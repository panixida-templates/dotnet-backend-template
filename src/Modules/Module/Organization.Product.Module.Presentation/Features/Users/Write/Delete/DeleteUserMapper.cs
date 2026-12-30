using Organization.Product.Module.Application.Users.Write.Delete;

namespace Organization.Product.Module.Presentation.Features.Users.Write.Delete;

internal static class DeleteUserMapper
{
    internal static DeleteUserCommand ToCommand(Guid id) => new(id);
}
