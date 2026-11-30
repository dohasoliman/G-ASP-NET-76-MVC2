using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.ViewModels;

namespace MVC2.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        public PlansController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetPlansAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id,ct);
            return View(plan);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            var planDb = await _planRepository.GetPlanByIdAsync(id, ct);
            if (planDb is null || !planDb.IsActive)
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
