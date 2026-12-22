using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository , IMapper mapper,IMembershipRepository membershipRepository
            ,IAttachmentService attachmentService)
        {
           _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
           _attachmentService = attachmentService;
        }
        private const string PhotosFolder = "MembersPictures";

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
                return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();

            var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);

            if(string.IsNullOrEmpty(photo))
                return false;

            var member = _mapper.Map<Member>(model);
            member.Phone = photo;
            var result = await _memberRepository.AddAsync(member, ct) > 0;

            if (!result)
                _attachmentService.Delete(photo, PhotosFolder);
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        { 
           var members = await _memberRepository.GetAllAsync(ct);

            //var membersViewModels = members.Select(m => new MemberViewModel
            //  {
            //    Id = m.Id,
            //    Name = m.Name,
            //    Email = m.Email,
            //    Phone = m.Phone,
            //    Gender =m.Gender.ToString()
            // });
            var membersViewModels = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
            return membersViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId ,now,ct);
            if(member == null)
                return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership=member.MemberSubscriptions.FirstOrDefault();
            #region Part 01
            //var viewModel = new MemberDetailsViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToString(),
            //    Address = $"{member.Address.BuildingNumber} _ {member.Address.Street} _ {member.Address.City}",
            //    PlanName = membership?.Plan.Name,
            //    MembershipStartDate = membership?.StartDate.ToShortDateString(),
            //    MembershipEndDate = membership?.EndDate.ToShortDateString(),
            //    MembershipStatus = membership is null ? null :
            //   membership?.StartDate <= now?"Active":"Upcoming"
            //};
            #endregion
            if (membership is not null)
                viewModel.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";

            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
                return member is null? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if( member is null ) return false;

            var now= DateTime.Now;
            if(await _membershipRepository.AnyAsync(m => m.MemberId==memberId&&m.EndDate>now ,ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct) > 0;

            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, PhotosFolder);
            }
                return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);
            if(member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id !=id, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id !=id, ct))
                return false;
            //Map The new values from vm into the existing Member Entity [Tracked Entity]
            _mapper.Map<UpdateMemberViewModel, Member>(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _memberRepository.GetPhotoAsync(memberId, ct);
        }
    }
}
