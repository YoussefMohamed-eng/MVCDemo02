using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Memberships;

namespace MVCDemo03.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
           _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _membershipService.GetAllMembershipsAsync(ct));

        #region Create
        [HttpGet]
        public async Task<IActionResult>Create(int?memberId,CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model ,CancellationToken ct)
        {
            if(ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if(result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Can not create the membership");
            }
            await PopulateDropDownAsync(ct);
            return View(model);
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlasForDropDownAsync(ct) ,"Id","Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }
        #endregion

        #region Cancel
        [HttpPost]
        public async Task<IActionResult> Cancel (int id ,CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Membership cancelled";
            else
                TempData["ErrorMessage"] = "Can not cancel the membership";

            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
