using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class SessionService : ISessionService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public bool CreateSession(CreateSessionViewModel CreatedSession)
    {
        try
        {
            // Check if Trainer exists
            if (!IsTrainerExisit(CreatedSession.TrainerId))
                return false;

            // Check if Category exists
            if (!IsCategoryExisit(CreatedSession.CategoryId))
                return false;

            // Check if StartDate is before EndDate
            if (!IsDateTimeVaild(CreatedSession.StartDate, CreatedSession.EndDate))
                return false;

            var SessionEntity = _mapper.Map<Session>(CreatedSession);
            _unitOfWork.GetRepository<Session>().Add(SessionEntity);
            return _unitOfWork.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Create Session Failed {ex}");
            return false;
        }

    }

    public IEnumerable<SessionViewModel> GetAllSessions()
    {
        var Sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
        if (!Sessions.Any())
            return [];
        // return Sessions.Select(S => new SessionViewModel
        // {
        //     Id = S.Id,
        //     Description = S.Description,
        //     StartDate = S.StartDate,
        //     EndDate = S.EndDate,
        //     capacity = S.Capacity,
        //     TrainerName = S.SessionTrainer.Name,
        //     CategoryName = S.SessionCategory.CategoryName,
        //     AvailableSlots = S.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(S.Id)
        // 
        // });

        var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions);
        foreach (var session in MappedSessions)
            session.AvailableSlots = session.capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);
        return MappedSessions;

    }

    public SessionViewModel? GetSessionById(int sessionId)
    {
        var Session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
        if (Session is null)
            return null;

        // return new SessionViewModel
        // {
        //     Description = Session.Description,
        //     TrainerName = Session.SessionTrainer.Name,
        //     CategoryName = Session.SessionCategory.CategoryName,
        //     StartDate = Session.StartDate,
        //     EndDate = Session.EndDate,
        //     capacity = Session.Capacity,
        //     AvailableSlots = Session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(Session.Id)
        // };

        var MappedSession = _mapper.Map<Session, SessionViewModel>(Session);
        MappedSession.AvailableSlots = MappedSession.capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(MappedSession.AvailableSlots);
        return MappedSession;
    }

    public UpdateSessionViewModel? GetSessionToUpdate(int sessionId)
    {
        var session = _unitOfWork.SessionRepository.GetById(sessionId);
        if (!IsSessionAvailableForUpdating(session!))
            return null;

        return _mapper.Map<UpdateSessionViewModel>(session);
    }

    public bool UpdatedSession(UpdateSessionViewModel UpdatedSession, int sessionId)
    {
        try
        {
            var Session = _unitOfWork.SessionRepository.GetById(sessionId);

            if (!IsSessionAvailableForUpdating(Session!))
                return false;
            if (!IsTrainerExisit(UpdatedSession.TrainerId))
                return false;
            if (!IsDateTimeVaild(UpdatedSession.StartDate, UpdatedSession.EndDate))
                return false;

            _mapper.Map(UpdatedSession, Session);
            Session!.UpdatedAt = DateTime.Now;
            _unitOfWork.SessionRepository.Update(Session);
            return _unitOfWork.SaveChanges() > 0;

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Update Session Failed {ex}");
            return false;
        }
    }

    public bool RemoveSession(int sessionId)
    {
        try
        {
            var Session = _unitOfWork.SessionRepository.GetById(sessionId);

            if (!IsSessionAvailableForRemoving(Session!))
                return false;
            _unitOfWork.SessionRepository.Delete(Session!);
            return _unitOfWork.SaveChanges() > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Remove Session Failed {ex}");
            return false;
        }

    }

    public IEnumerable<TrainerSelectViewModel> GetTrainerForDropDown()
    {
        var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
        return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(Trainers);
        ;
    }

    public IEnumerable<CategorySelectViewModel> GetCategoryForDropDown()
    {
        var Categories = _unitOfWork.GetRepository<Category>().GetAll();
        return _mapper.Map<IEnumerable<CategorySelectViewModel>>(Categories);
    }

    #region Helper Methods

    private bool IsTrainerExisit(int TrainerId)
    {
        return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;
    }

    private bool IsCategoryExisit(int CategoryId)
    {
        return _unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;
    }

    private bool IsDateTimeVaild(DateTime StartDate, DateTime EndDate)
    {
        return StartDate < EndDate && DateTime.Now < StartDate;
    }

    private bool IsSessionAvailableForUpdating(Session session)
    {
        if (session is null)
            return false;

        // If Session Completed - No Update Allowed
        if (session.StartDate < DateTime.Now)
            return false;

        // If Session Started - No Update Allowed
        if (session.StartDate >= DateTime.Now)
            return false;

        // if Session Has Active Bookings - No Update Allowed
        var HasActiveBookings = _unitOfWork
            .SessionRepository.GetCountOfBookedSlots(session.Id) > 0;

        if (HasActiveBookings)
            return false;

        return true;

    }

    private bool IsSessionAvailableForRemoving(Session session)
    {
        if (session is null)
            return false;

        // If Session Started - No Delete Allowed
        if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now)
            return false;

        // If Session Is UpComong - No Delete Allowed
        if (session.StartDate > DateTime.Now)
            return false;

        // if Session Has Active Bookings - No Delete Allowed
        var HasActiveBookings = _unitOfWork
            .SessionRepository.GetCountOfBookedSlots(session.Id) > 0;

        if (HasActiveBookings)
            return false;

        return true;

    }




    #endregion



}
