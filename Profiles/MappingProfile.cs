using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.ViewModels.Member;
using GymSystem_backend.ViewModels.MemberShip;
using GymSystem_backend.ViewModels.Trainer;
using GymSystem_backend.ViewModels.SessionViewModels;

namespace GymSystem_backend.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MemberShipMapping();
            SessionMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender,
                    opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address,
                    opt => opt.MapFrom(S => new Address
                    {
                        BuildingNumber = S.BuildingNumber,
                        Street = S.Street,
                        Country = S.Country
                    }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber,
                    opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street,
                    opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.Country,
                    opt => opt.MapFrom(S => S.Address.Country));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.Address, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.Country = S.Country;
                    D.UpdatedAt = DateTime.UtcNow;
                });
        }
        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.HireDate,
                    opt => opt.MapFrom(S => S.CreatedAt))
                .ForMember(D => D.Specialties,
                    opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Gender,
                    opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.DateOfBirth,
                    opt => opt.MapFrom(S => S.DateOfBirth.ToString("dd MMM yyyy")))
                .ForMember(D => D.Address,
                    opt => opt.MapFrom(S =>
                        $"{S.Address.BuildingNumber} {S.Address.Street}, {S.Address.Country}"));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(D => D.Specialties,
                    opt => opt.MapFrom(S => S.Speciality))
                .ForMember(D => D.BuildingNumber,
                    opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street,
                    opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.Country,
                    opt => opt.MapFrom(S => S.Address.Country));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Speciality,
                    opt => opt.MapFrom(S => S.Specialties!.Value))
                .ForMember(D => D.Address,
                    opt => opt.MapFrom(S => new Address
                    {
                        BuildingNumber = S.BuildingNumber,
                        Street = S.Street,
                        Country = S.Country
                    }));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.Speciality,
                    opt => opt.MapFrom(S => S.Specialties!.Value))
                .ForMember(D => D.Address, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Street = S.Street;
                    D.Address.Country = S.Country;
                });
        }
        private void MemberShipMapping()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(D => D.MemberName,
                    opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName,
                    opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();


        }
        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerName,
                    opt => opt.MapFrom(S => S.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(D => D.Capacity,
                    opt => opt.Ignore());

            CreateMap<Trainer, TrainerSelectViewModel>();
        }

    }
}