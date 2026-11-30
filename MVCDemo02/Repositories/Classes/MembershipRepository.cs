using Microsoft.EntityFrameworkCore;
using MVCDemo02.Contexts;
using MVCDemo02.Entities;
using MVCDemo02.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
