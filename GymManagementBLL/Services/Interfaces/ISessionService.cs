using GymManagementBLL.ViewModels.SessionViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface ISessionService
{
    IEnumerable<SessionViewModel> GetAllSessions();
    SessionViewModel? GetSessionById(int sessionId);
    bool CreateSession(CreateSessionViewModel CreatedSession);

    UpdateSessionViewModel? GetSessionToUpdate(int sessionId);
    bool UpdatedSession(UpdateSessionViewModel UpdatedSession, int sessionId);
    bool RemoveSession(int sessionId);
    IEnumerable<TrainerSelectViewModel> GetTrainerForDropDown();
    IEnumerable<CategorySelectViewModel> GetCategoryForDropDown();


}
