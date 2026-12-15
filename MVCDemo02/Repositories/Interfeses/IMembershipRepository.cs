using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMembershipRepository 
    {
        Task<int> AddAsync(Membership entity, CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate , CancellationToken ct = default);
        Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
