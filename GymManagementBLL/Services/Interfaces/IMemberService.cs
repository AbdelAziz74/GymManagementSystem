using GymManagementBLL.ViewModels.MemberViewModels;

namespace GymManagementBLL.Services.Interfaces;

public interface IMemberService
{
    IEnumerable<MemberViewModel> GetAllMembers();
    bool CreateMember(CreateMemberViewModel createdMember);
    MemberViewModel? GetMemberDetails(int MemberId);
    HealthRecordViewModel? GetHealthRecordViewModelDetails(int MemberId);
    MemberToUpdateViewModel? GetMemberToUpdate(int MemberId);
    bool UpdateMemberDetails(int id, MemberToUpdateViewModel UpdatedMember);
    bool RemoveMember(int MemberId);
}
