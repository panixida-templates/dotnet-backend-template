using System.Linq.Expressions;

using Organization.Product.Module.Domain.Users.Enumerations;

namespace Organization.Product.Module.Domain.Users.Specifications;

public sealed class UserByRoleSpecification(UserRole role) : Specification<User>
{
    public override Expression<Func<User, bool>> ToExpression()
    {
        return item => item.Role == role;
    }
}
