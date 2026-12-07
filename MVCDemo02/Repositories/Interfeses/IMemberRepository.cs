using MVCDemo03.Entities;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct =default);
    }
}
