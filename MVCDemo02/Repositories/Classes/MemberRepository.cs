using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MemberRepository :GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) :base(dbContext)
        {
            _dbContext = dbContext;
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





        
    }
}
