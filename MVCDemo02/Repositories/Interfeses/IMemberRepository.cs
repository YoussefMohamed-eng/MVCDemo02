using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct =default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now,CancellationToken ct =default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<int> AddAsync(Member Entity ,CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member,bool>> predicate,bool tracking =false ,CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
    }
}
