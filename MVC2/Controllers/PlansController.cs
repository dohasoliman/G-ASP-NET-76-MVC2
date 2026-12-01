using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.ViewModels;
using System.Numerics;

namespace MVC2.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;

        private readonly IMembershipRepository _membershipRepository;

        public PlansController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index()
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
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id,ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var planDb = await _planRepository.GetPlanByIdAsync(id, ct);
            if (planDb is null || !planDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.Price = plan.Price;
            planDb.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct);
            if(result > 0)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "failed to edit");
            return View(plan);
        }
    }
}
