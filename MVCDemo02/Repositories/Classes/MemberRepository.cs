using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member Entity, CancellationToken ct = default)
        {
            _dbContext.Members.Add(Entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        
          => await _dbContext.Members.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            return await (tracking ? _dbContext.Members.FirstOrDefaultAsync(predicate, ct):_dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate ,ct));
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;

            }

        }



        
    }
}
