using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
        

        public MemberRepository(GymDbContext dbContext) :base(dbContext)
        {
            
        }

       

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int id,DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                            .Include(m => m.MemberSubscriptions
                                            .Where(ms => ms.EndDate > now)
                                            .OrderBy(ms => ms.StartDate)
                                            .Take(1))
                                            .ThenInclude(ms => ms.Plan)
                                            .FirstOrDefaultAsync(m => m.Id == id, ct);
                                            

        }

        public async Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return Set.AsNoTracking().Where(m => m.Id == memberId)
                .Select(m => m.Photo)
                .FirstOrDefault();
        }
    }
}
