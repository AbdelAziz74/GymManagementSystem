using AutoMapper;
using GymManagementBLL.ViewModels.MemberShipViewModels;
using GymManagementBLL.ViewModels.MemberViewModels;
using GymManagementBLL.ViewModels.PlanViewModels;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;

namespace GymManagementBLL;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        MapSession();
        MapMember();
        MapTrainer();
        MapPlan();
        MapMemberShip();
    }

    private void MapSession()
    {
        CreateMap<Session, SessionViewModel>()
            .ForMember(dest => dest.CategoryName, Options => Options.MapFrom(src => src.SessionCategory.CategoryName))
            .ForMember(dest => dest.TrainerName, Options => Options.MapFrom(src => src.SessionTrainer.Name))
            .ForMember(dest => dest.AvailableSlots, Options => Options.Ignore());

        CreateMap<CreateSessionViewModel, Session>();

        CreateMap<UpdateSessionViewModel, Session>().ReverseMap();

        CreateMap<Trainer, TrainerSelectViewModel>();
        CreateMap<Category, CategorySelectViewModel>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.CategoryName));
    }
    private void MapMember()
    {
        // CreateMap<CreateMemberViewModel, Member>()
        //     .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
        //     { 
        //         BuildingNumber = src.BuildingNumber,
        //         Street = src.Street,
        //         City = src.City,
        //     }));

        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src))
            .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));

        CreateMap<CreateMemberViewModel, Address>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City));

        CreateMap<HealthRecordViewModel, HealthRecord>().ReverseMap();

        CreateMap<Member, MemberViewModel>()
            .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
            .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

        CreateMap<Member, MemberToUpdateViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

        CreateMap<MemberToUpdateViewModel, Member>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Photo, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.Street = src.Street;
                dest.Address.City = src.City;
                dest.UpdatedAt = DateTime.Now;
            });

    }
    private void MapTrainer()
    {
        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuildingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }));
        CreateMap<Trainer, TrainerViewModel>();
        CreateMap<Trainer, TrainerToUpdateViewModel>()
            .ForMember(dist => dist.Street, opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dist => dist.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dist => dist.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));

        CreateMap<TrainerToUpdateViewModel, Trainer>()
        .ForMember(dest => dest.Name, opt => opt.Ignore())
        .AfterMap((src, dest) =>
        {
            dest.Address.BuildingNumber = src.BuildingNumber;
            dest.Address.City = src.City;
            dest.Address.Street = src.Street;
            dest.UpdatedAt = DateTime.Now;
        });
    }
    private void MapPlan()
    {
        CreateMap<Plan, PlanViewModel>();
        CreateMap<Plan, UpdatePlanViewModel>().ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
        CreateMap<UpdatePlanViewModel, Plan>()
       .ForMember(dest => dest.Name, opt => opt.Ignore())
       .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

    }
    private void MapMemberShip()
    {
        CreateMap<MemberShip, MemberShipViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

        CreateMap<CreateMemberShipViewModel, MemberShip>();
        CreateMap<Plan, PlanForSelectListViewModel>();
        CreateMap<Member, NameForSelectListViewModel>();




    }



}
