using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MemberViews;
using MVC2.ViewModels.PlanViews;

namespace MVC2.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;

            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                DateOfBirth = createMember.DateOfBirth,
                Gender = createMember.Gender,
                Address = new Address() { BuildingNum = createMember.BuildingNumber, City = createMember.City, Street = createMember.Street}
            };
            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemebersAsync(CancellationToken ct = default)
        {
           var members = await _memberRepository.GetMembersAsync(ct);
            var memberViewModels = members.Select(M => new MemberViewModel()
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Gender = M.Gender.ToString(),
            });
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;

            var memberDetailsViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNum} - {member.Address.Street} - {member.Address.City}"
            };
            return memberDetailsViewModel;
        }
    }
}
