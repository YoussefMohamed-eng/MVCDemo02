using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}
