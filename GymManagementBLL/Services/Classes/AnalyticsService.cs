using GymManagementBLL.ViewModels.AnalyticsViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public AnalyticsViewModel GetAnalyticsData()
    {
        var Sessions = _unitOfWork.SessionRepository.GetAll();
        return new AnalyticsViewModel
        {
            ActiveMembers = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.Status == "Active").Count(),
            TotalMembers = _unitOfWork.GetRepository<Member>().GetAll().Count(),
            TotalTrainers = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),
            // UpcomingSessions = _unitOfWork.GetRepository<Session>().GetAll(X => X.StartDate > DateTime.Now).Count(),
            // OngoingSessions = _unitOfWork.GetRepository<Session>().GetAll(X => X.StartDate <= DateTime.Now && X.EndDate >= DateTime.Now).Count(),
            UpcomingSessions = Sessions.Count(X => X.StartDate > DateTime.Now),
            OngoingSessions = Sessions.Count(X => X.StartDate <= DateTime.Now && X.EndDate >= DateTime.Now),
            CompletedSessions = Sessions.Count(X => X.EndDate < DateTime.Now)
        };
    }
}
