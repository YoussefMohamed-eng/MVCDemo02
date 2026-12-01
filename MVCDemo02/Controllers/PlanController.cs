using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCDemo02.Contexts;
using MVCDemo02.Entities;
using MVCDemo02.Repositories.Classes;
using MVCDemo02.Repositories.Interfeses;
using MVCDemo02.ViewModels;

namespace MVCDemo02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        //private readonly IPlanRepository _planRepository = new PlanRepository();

        public PlanController(IPlanRepository planRepository , IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        #region Index and IndexTest
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var plansViewModels = plans.Select(p =>new PlanViewModel()
            {
                Id = p.Id,
                Description =p.Description,
                DurationDays =p.DurationDays,
                Name =p.Name,
                IsActive =p.IsActive,
                Price = p.Price

            });
            return View(plansViewModels);
        }
        #endregion


        #region Edit [GET & POST]

        #region ViewData VS ViewBag VS TempData 
        /*
         * View Data , View Bag
         * Send extra data between controller and view
         * Both use the same storage
         * Both are available in the current HTTP Request
         
         
         * Pass Data Controller ===> View
         * Pass Data View ===> Layout
         * Pass Data View ===> PartialView
         
         
         *ViewData ===> object ===>explicit casting
         *ViewBag ===> Dynamic ===> no explicit casting
         
         
         *TempData
         *Send extra data between Different HTTP Request
         *Survive against the redirect
         
         
         *TempData["Message"] = "Plan edited Successfully"
         *return RedirectToAction("Index")
         
         
         *View : @TempData["Message"]
         
         
         *TempData.Peek("Key") : Read without marking the delete
         *TempData.Keep("Key") : Keep data for another request
         

         */
        #endregion
        [HttpGet]
      
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
             if(hasCurrentMembershipAsync)
             {
                TempData["ErrorMessage"] = "This Plan can't be edited";

                return RedirectToAction(nameof(Index));
             }
            var planViewModel = new UpdatePlanViewModel()
            {
                PlanName=plan.Name,
                Description=plan.Description,
                DurationDays=plan.DurationDays,
                Price =plan.Price
            };
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Action filter
        public async Task<IActionResult> Edit([FromRoute]int id ,UpdatePlanViewModel updatedPlan,CancellationToken ct )
        {
            if (!ModelState.IsValid) return View(updatedPlan);
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            var hasCurrentMembershipAsync = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasCurrentMembershipAsync)
            {
                TempData["ErrorMessage"] = "This Plan can't be edited";

                return RedirectToAction(nameof(Index));
            }
            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct)>0;
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty , "Plan failed to update");
                return View(updatedPlan);
            }
        }

        #endregion

    }
}
