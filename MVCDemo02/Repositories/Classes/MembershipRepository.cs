using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Membership entity, CancellationToken ct)
        {
            await _dbContext.Memberships.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
            return entity.Id;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<List<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dbContext.Memberships.AsNoTracking()
                .Include(m => m.Plan)
                .Include(m => m.Member);

            if(predicate is not null)
            {
                query= query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.Where(m=>m.MemberId ==memberId && m.EndDate>now)
                .MaxAsync(m=>(DateTime?)m.EndDate,ct);
        }
    }
}
