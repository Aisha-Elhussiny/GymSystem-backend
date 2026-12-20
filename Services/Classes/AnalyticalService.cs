using GymSystem_backend.Repositories.Interfaces;
using GymSystem_backend.Services.Interfaces;
using GymSystem_backend.ViewModels.AnalyticalModel;

namespace GymSystem_backend.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IPlanRepositories planRepositories;

        public AnalyticalService(IMemberRepository memberRepository ,
                                  ITrainerRepository trainerRepository ,
                                  IMembershipRepository membershipRepository ,
                                  ISessionRepository sessionRepository,
                                  IPlanRepositories planRepositories )
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
            this.sessionRepository = sessionRepository;
            this.planRepositories = planRepositories;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await planRepositories.GetPlansAsync(p => p.IsActive, ct);
            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(m => m.MemberSubscription.Any(s => s.StartDate <= now && s.EndDate > now)),
                UpcomingSessions = await sessionRepository.CountAsync(s => s.StartDate > now),
                OngoingSessions = await sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now),
                CompletedSessions = await sessionRepository.CountAsync(s => s.EndDate <= now),
                ActivePlans = activePlans.Count()


            };
          
        }
    }
}
