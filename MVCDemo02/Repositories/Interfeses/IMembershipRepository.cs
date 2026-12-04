using MVCDemo02.Entities;
using System.Linq.Expressions;

namespace MVCDemo02.Repositories.Interfeses
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate , CancellationToken ct = default);
    }
}
