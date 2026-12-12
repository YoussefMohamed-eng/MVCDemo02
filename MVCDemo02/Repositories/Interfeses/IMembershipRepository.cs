using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate , CancellationToken ct = default);
    }
}
