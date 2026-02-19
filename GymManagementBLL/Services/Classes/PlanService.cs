using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class PlanService : IPlanService
{
    private readonly IUnitOfWork _unitOfWork;

    public PlanService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public IEnumerable<PlanViewModel> GetAllPlans()
    {
        var Plans = _unitOfWork.GetRepository<Plan>().GetAll();
        if (Plans is null || !Plans.Any())
            return [];

        return Plans.Select(P => new PlanViewModel()
        {
            Id = P.Id,
            Name = P.Name,
            Description = P.Description,
            DurationDays = P.DurationDays,
            Price = P.Price,
            IsActive = P.IsActive
        });

    }

    public PlanViewModel? GetPlanById(int PlanId)
    {
        var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (Plan is null)
            return null;

        return new PlanViewModel()
        {
            Id = Plan.Id,
            Name = Plan.Name,
            Description = Plan.Description,
            DurationDays = Plan.DurationDays,
            Price = Plan.Price,
            IsActive = Plan.IsActive
        };
    }

    public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
    {
        var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (Plan is null || Plan.IsActive == false || HasActiveMemberships(PlanId))
            return null;
        return new UpdatePlanViewModel()
        {
            Description = Plan.Description,
            DurationDays = Plan.DurationDays,
            Price = Plan.Price,
            PlanName = Plan.Name,
        };


    }

    public bool UpdatePlan(int PlanId, UpdatePlanViewModel updatedPlan)
    {
        var Plan = _unitOfWork.GetRepository<Plan>().GetById(PlanId);
        if (Plan is null || HasActiveMemberships(PlanId))
            return false;
        try
        {
            (Plan.Description, Plan.Price, Plan.DurationDays, Plan.UpdatedAt) = (updatedPlan.Description, updatedPlan.Price, updatedPlan.DurationDays, DateTime.Now);
            return _unitOfWork.SaveChanges() > 0;
        }
        catch { return false; }
    }

    // Soft Delete
    public bool ToggleStatus(int PlanId)
    {
        try
        {
            var Repo = _unitOfWork.GetRepository<Plan>();
            var Plan = Repo.GetById(PlanId);
            if (Plan is null || HasActiveMemberships(PlanId))
                return false;

            Plan.IsActive = Plan.IsActive == true ? false : true;
            Plan.UpdatedAt = DateTime.Now;

            Repo.Update(Plan);
            return _unitOfWork.SaveChanges() > 0;
        }
        catch
        { return false; }
    }

    #region Helper

    private bool HasActiveMemberships(int PlanId)
    {
        var ActiveMemberships = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.PlanId == PlanId && X.Status == "Active");
        return ActiveMemberships.Any();
    }

    #endregion
}
