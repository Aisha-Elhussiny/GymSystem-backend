using AutoMapper;
using AutoMapper.Execution;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Member;

namespace GymSystem_backend.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;

        public MemberService(IMemberRepository MemberRepo , IMapper Mapper)
        {
            memberRepo = MemberRepo;
            mapper = Mapper;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Email == createMember.Email)) 
            return false;
            if (await memberRepo.CheckEmailPhoneAsync(M => M.Phone == createMember.Phone)) 
            return false;

            var member = mapper.Map<Member>(createMember);
           var result = await memberRepo.AddAsync(member, ct)>0;
            return result;    
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
           var members =await memberRepo.GetAllMembersAsync(ct);
            var MemberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return MemberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member =await memberRepo.GetByIdAsync(id, ct);
            if (member == null)
            {
                return null;
            }
            var MemberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone.ToString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.Street}-{member.Address.Country}",
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
              
            };
            return MemberVM;
        }

        Task<bool> IMemberService.AddAsync(CreateMemberViewModel createMember, CancellationToken ct)
        {
            throw new NotImplementedException();
        }
    }
}
