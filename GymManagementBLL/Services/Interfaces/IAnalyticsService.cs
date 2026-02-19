using GymManagementBLL.ViewModels.AnalyticsViewModels;

namespace GymManagementBLL.Services;

public interface IAnalyticsService
{
    AnalyticsViewModel GetAnalyticsData();
}
