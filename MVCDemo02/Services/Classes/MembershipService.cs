using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Memberships;
using System.Runtime.CompilerServices;

namespace MVCDemo03.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository membershipRepository,IPlanRepository planRepository,IMemberRepository memberRepository ,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
           _planRepository = planRepository;
           _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now, tracking: true, ct: ct);
                if(membership is null) return false;
            int affected;
            if(membership.StartDate > now) //Upcoming
            {
                affected = await _membershipRepository.DeleteAsync(membership ,ct);
            }
            else //active
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanByIdAsync(model.PlanId,ct);
            if(plan is null || !plan.IsActive)
                return false;

            var now = DateTime.Now;

            var startDate = model.StartDate ?? now;

            if(startDate.Date<now.Date)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if(latestEndDate.HasValue && startDate<latestEndDate.Value)
                startDate = latestEndDate.Value;

            var entity = new Membership()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate =startDate.AddDays(plan.DurationDays)
            };
            return await _membershipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            //var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(m => m.EndDate > now, ct);
            //Get All Memberships{Expired _Active _Upcoming}
            var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members =await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlasForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            plans = plans.Where(p => p.IsActive);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
