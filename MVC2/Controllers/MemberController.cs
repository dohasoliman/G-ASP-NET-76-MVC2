using Microsoft.AspNetCore.Mvc;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MemberViews;

namespace MVC2.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMemebersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var member =  await _memberService.GetMemberAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "member not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);
            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "invalid email/phone");
                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member added successfully";
            return RedirectToAction("Index");
        }
    }
}
