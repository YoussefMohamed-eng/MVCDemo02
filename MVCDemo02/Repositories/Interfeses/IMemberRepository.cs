using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMemberRepository :IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now,CancellationToken ct =default);
       
    }
}
