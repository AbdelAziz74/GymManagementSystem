using GymManagementBLL.ViewModels.PlanViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface IPlanService
{
    IEnumerable<PlanViewModel> GetAllPlans();
    PlanViewModel? GetPlanById(int PlanId);
    UpdatePlanViewModel? GetPlanToUpdate(int PlanId);
    bool UpdatePlan(int PlanId, UpdatePlanViewModel updatedPlan);
    bool ToggleStatus(int PlanId);
}
