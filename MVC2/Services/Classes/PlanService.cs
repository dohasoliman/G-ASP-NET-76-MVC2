using MVC2.Entities;
using MVC2.Repositories.Classes;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.PlanViews;

namespace MVC2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetPlansAsync();
            var planViewModels = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive,
            });
            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlanByToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            var flag = await _membershipRepository.AnyAsync(M => M.PlansId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return planViewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var planDb = await _planRepository.GetPlanByIdAsync(id, ct);
            if (planDb is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.PlansId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            planDb.IsActive = !planDb.IsActive;
            planDb.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
             
        }

        public async Task<bool> UpdatPlanAsync(int id, EditPlanViewModel viewModel, CancellationToken ct = default)
        {
            var planDb = await _planRepository.GetPlanByIdAsync(id, ct);
            if (planDb is null || !planDb.IsActive) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.PlansId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            planDb.Description = viewModel.Description;
            planDb.DurationDays = viewModel.DurationDays;
            planDb.Price = viewModel.Price;
            planDb.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }
    }
}
