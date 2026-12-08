using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.ViewModels.Member;

namespace GymSystem_backend.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
        }
        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<CreateMemberViewModel, Member>();
               
        }
    }
}
