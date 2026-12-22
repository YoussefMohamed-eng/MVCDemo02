using MVCDemo03.ViewModels.Analytics;

namespace MVCDemo03.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct);
    }
}
