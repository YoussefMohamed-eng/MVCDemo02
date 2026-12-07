using Microsoft.AspNetCore.Mvc;
using MVCDemo03.Services.Interfaces;

namespace MVCDemo03.Controllers
{
    public class MemberController :Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
           _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
    }
}
