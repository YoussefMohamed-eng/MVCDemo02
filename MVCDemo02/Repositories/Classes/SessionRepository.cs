using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class SessionRepository : ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Session>> GetAllAsync(CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking().ToListAsync(ct);

        public async Task<IEnumerable<Session>> GetAllWithTrainerAsync(CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking()
                               .Include(s => s.Trainer)
                               .OrderByDescending(s => s.StartDate)
                               .ToListAsync(ct);

        public async Task<Session?> GetByIdAsync(int id, CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking()
                               .Include(s => s.Trainer)
                               .FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task<Session?> FirstOrDefaultAsync(Expression<Func<Session, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Session> query = _dbContext.Sessions;
            if (!tracking) query = query.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
            => await _dbContext.Sessions.AsNoTracking().AnyAsync(predicate, ct);

        public async Task<int> CountAsync(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
            => predicate is null
                ? await _dbContext.Sessions.CountAsync(ct)
                : await _dbContext.Sessions.CountAsync(predicate, ct);

        public async Task<int> AddAsync(Session entity, CancellationToken ct = default)
        {
            _dbContext.Sessions.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default) => await SaveAsync(ct);

        public async Task<int> DeleteAsync(Session entity, CancellationToken ct = default)
        {
            _dbContext.Sessions.Remove(entity);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}
