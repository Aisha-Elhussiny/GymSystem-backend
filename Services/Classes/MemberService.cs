using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.Member;

namespace GymSystem_backend.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;

        public MemberService(IMemberRepository MemberRepo)
        {
            memberRepo = MemberRepo;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
           var members =await memberRepo.GetAllMembersAsync(ct);
            var MemberVM = members.Select(m => new MemberViewModel()
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone.ToString(),
                Gender = m.Gender.ToString(),
            });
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
    }
}
