using AutoMapper;
using GymManagementBLL.Services.AttachmentService;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Services.Classes;

public class MemberService : IMemberService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IAttachmentService _attachmentService;

    public MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _attachmentService = attachmentService;
    }

    public bool CreateMember(CreateMemberViewModel createdMember)
    {
        try
        {


            // If One Of Them Exists, Return False
            if (IsEmailExists(createdMember.Email) || IsPhonelExists(createdMember.Phone))
                return false;

            // If Not, Create The Member And Return True If Added

            //var member = new Member()
            //{
            //    Name = createdMember.Name,
            //    Email = createdMember.Email,
            //    Phone = createdMember.Phone,
            //    Gender = createdMember.Gender,
            //    DateOfBirth = createdMember.DataOfBirth,
            //    Address = new Address()
            //    {
            //        BuildingNumber = createdMember.BuildingNumber,
            //        Street = createdMember.Street,
            //        City = createdMember.City
            //    },
            //    HealthRecord = new HealthRecord()
            //    {
            //        Height = createdMember.HealthRecordViewModel.Height,
            //        Weight = createdMember.HealthRecordViewModel.Weight,
            //        BloodType = createdMember.HealthRecordViewModel.BloodType,
            //        Note = createdMember.HealthRecordViewModel.Note
            //    }
            //};
            var PhotoName = _attachmentService.Upload("members", createdMember.PhotoFile);
            if (string.IsNullOrEmpty(PhotoName))
                return false;


            var MemberEntity = _mapper.Map<Member>(createdMember);
            MemberEntity.Photo = PhotoName;
            _unitOfWork.GetRepository<Member>().Add(MemberEntity);
            bool IsCreated = _unitOfWork.SaveChanges() > 0;

            if (!IsCreated)
            {
                _attachmentService.Delete(PhotoName, "members");
                return false;
            }
            else
            {
                return IsCreated;
            }

        }
        catch (Exception)
        {
            return false;
        }
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        var Members = _unitOfWork.GetRepository<Member>().GetAll();
        if (Members is null || !Members.Any())
            return [];

        /// var MemberViewModels = new List<MemberViewModel>();
        /// foreach (var Member in Members)
        /// {
        ///     var memberViewModel = new MemberViewModel()
        ///     {
        ///         Id = Member.Id,
        ///         Name = Member.Name,
        ///         Photo = Member.Photo,
        ///         Email = Member.Email,
        ///         Phone = Member.Phone,
        ///         Gender = Member.Gender.ToString()
        ///     };
        ///     MemberViewModels.Add(memberViewModel);
        /// }

        // var MemberViewModels = Members.Select(Member => new MemberViewModel
        // {
        //     Id = Member.Id,
        //     Name = Member.Name,
        //     Photo = Member.Photo,
        //     Email = Member.Email,
        //     Phone = Member.Phone,
        //     Gender = Member.Gender.ToString()
        // });

        var MemberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(Members);

        return MemberViewModels;

    }

    public HealthRecordViewModel? GetHealthRecordViewModelDetails(int MemberId)
    {
        var MemberHealthRecord = _unitOfWork.GetRepository<HealthRecord>().GetById(MemberId);
        if (MemberHealthRecord is null)
            return null;
        // return new HealthRecordViewModel()
        // {
        //     Height = MemberHealthRecord.Height,
        //     Weight = MemberHealthRecord.Weight,
        //     BloodType = MemberHealthRecord.BloodType,
        //     Note = MemberHealthRecord.Note
        // };
        return _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);

    }

    public MemberViewModel? GetMemberDetails(int MemberId)
    {
        var Member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (Member is null)
            return null;

        //var ViewModel = new MemberViewModel()
        //{
        //    Name = Member.Name,
        //    Email = Member.Email,
        //    Phone = Member.Phone,
        //    Gender = Member.Gender.ToString(),
        //    DateOfBirth = Member.DateOfBirth.ToShortDateString(),
        //    Address = $"{Member.Address.BuildingNumber} - {Member.Address.Street} - {Member.Address.City}",
        //    Photo = Member.Photo,
        //};

        var ViewModel = _mapper.Map<MemberViewModel>(Member);
        // Active Membership
        var ActiveMembership = _unitOfWork.GetRepository<MemberShip>().GetAll(X => X.MemberId == MemberId && X.Status == "Active").FirstOrDefault();
        if (ActiveMembership is not null)
        {
            ViewModel.MembershipStartDate = ActiveMembership.CreatedAt.ToShortDateString();
            ViewModel.MembershipEndDate = ActiveMembership.EndDate.ToShortDateString();
            var Plan = _unitOfWork.GetRepository<Plan>().GetById(ActiveMembership.PlanId);
            ViewModel.PlanName = Plan?.Name;
        }
        return ViewModel;
    }

    public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
    {
        var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (member is null)
            return null;
        /// return new MemberToUpdateViewModel()
        /// {
        ///     Name = member.Name,
        ///     Email = member.Email,
        ///     Phone = member.Phone,
        ///     BuildingNumber = member.Address.BuildingNumber,
        ///     City = member.Address.City,
        ///     Street = member.Address.Street,
        /// };

        return _mapper.Map<MemberToUpdateViewModel>(member);

    }

    public bool RemoveMember(int MemberId)
    {
        var MemberRepo = _unitOfWork.GetRepository<Member>();
        var MembershipRepo = _unitOfWork.GetRepository<MemberShip>();
        var member = _unitOfWork.GetRepository<Member>().GetById(MemberId);
        if (member is null)
            return false;
        var SessionsIds = _unitOfWork.GetRepository<MemberSession>().GetAll(X => X.MemberId == MemberId).Select(X => X.SessionId);

        var HasFutureSessions = _unitOfWork.GetRepository<Session>().GetAll(X => SessionsIds.Contains(X.Id) && X.StartDate > DateTime.Now).Any();
        if (HasFutureSessions)
            return false;
        var MemberShips = MembershipRepo.GetAll(X => X.MemberId == MemberId);
        try
        {
            if (MemberShips.Any())
                foreach (var membership in MemberShips)
                {
                    MembershipRepo.Delete(membership);
                }
            MemberRepo.Delete(member);
            var IsDeleted = _unitOfWork.SaveChanges() > 0;
            if (IsDeleted)
                _attachmentService.Delete(member.Photo, "members");

            return IsDeleted;

        }
        catch { return false; }

    }

    public bool UpdateMemberDetails(int id, MemberToUpdateViewModel UpdatedMember)
    {
        var MemberRepo = _unitOfWork.GetRepository<Member>();
        try
        {
            var emailExisit = _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == UpdatedMember.Email && X.Id != id);
            var phoneExisit = _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == UpdatedMember.Phone && X.Id != id);

            if (emailExisit.Any() || phoneExisit.Any())
                return false;
            var Member = MemberRepo.GetById(id);
            if (Member is null)
                return false;
            // Member.Email = UpdatedMember.Email;
            // Member.Phone = UpdatedMember.Phone;
            // Member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
            // Member.Address.Street = UpdatedMember.Street;
            // Member.Address.City = UpdatedMember.City;
            // Member.UpdatedAt = DateTime.Now;
            _mapper.Map(UpdatedMember, Member);
            MemberRepo.Update(Member);
            return _unitOfWork.SaveChanges() > 0;

        }
        catch { return false; }
    }

    #region HelperMethods

    private bool IsEmailExists(string email)
    {
        return _unitOfWork.GetRepository<Member>().GetAll(X => X.Email == email).Any();
    }
    private bool IsPhonelExists(string phone)
    {
        return _unitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
    }

    #endregion
}
