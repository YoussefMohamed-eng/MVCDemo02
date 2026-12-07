using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct=default);
    }
}
