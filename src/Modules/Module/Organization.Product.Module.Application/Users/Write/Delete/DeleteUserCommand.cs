namespace Organization.Product.Module.Application.Users.Write.Delete;

public sealed record DeleteUserCommand(Guid Id)
    : ICommand<Result>;
