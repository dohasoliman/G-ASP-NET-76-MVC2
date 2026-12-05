using Microsoft.AspNetCore.Mvc;
using MVC2.Services.Interfaces;

namespace MVC2.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index (CancellationToken ct = default)
        {
            var memberships = await  _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
    }
}
