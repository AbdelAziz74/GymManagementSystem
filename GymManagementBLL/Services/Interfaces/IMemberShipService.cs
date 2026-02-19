using GymManagementBLL.ViewModels.MemberShipViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface IMemberShipService
{
    IEnumerable<MemberShipViewModel> GetAllMemberShips();

    IEnumerable<PlanForSelectListViewModel> GetPlanForSelectListViewModels();

    IEnumerable<NameForSelectListViewModel> GetMemberForSelectListViewModels();
    bool CreateMemberShip(CreateMemberShipViewModel model);

    bool DeleteMemberShip(int memberId);


}

