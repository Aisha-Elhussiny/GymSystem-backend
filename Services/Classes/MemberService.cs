using AutoMapper;
using GymSystem_backend.Entities;
using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Member;

namespace GymSystem_backend.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<MemberShip> membershipRepo;

        public MemberService(IGenericRepository<Member> MemberRepo , 
            IMapper Mapper,
            IGenericRepository<MemberShip> MembershipRepo)
        {
            memberRepo = MemberRepo;
            mapper = Mapper;
            membershipRepo = MembershipRepo;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email)) 
            return false;
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone)) 
            return false;

            var member = mapper.Map<Member>(createMember);
           var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;    
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member is null)
                return false;

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id &&  M.EndDate > DateTime.Now ,ct);
            if (flag)
                return false;

            return await memberRepo.DeleteAsync(member, ct) > 0;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
           var members =await memberRepo.GetAllAsync(ct);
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

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member == null)
            {
                return null;
            }
            var MemVM = mapper.Map<UpdateMemberViewModel>(member);
            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member is null)
            return false;
            if (await memberRepo.AnyAsync(M => M.Email == updateMember.Email && M.Id != id))
                return false;
            if(await memberRepo.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id))
                return false;

            mapper.Map(updateMember, member);
            return await memberRepo.UpdateAsync(member, ct) > 0;

        }
    }
}
