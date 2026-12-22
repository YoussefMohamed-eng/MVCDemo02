using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Classes;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Plans;

namespace MVCDemo03.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
           _planService = planService;
        }

        #region Index and IndexTest
        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
           var plansViewModels = await _planService.GetAllPlansAsync(ct);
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
            var planViewModel = await _planService.GetPlanToUpdateAsync(id , ct);
            if (planViewModel == null) 
            {
                TempData["ErrorMessage"] = "This plan can not be edited";
                return RedirectToAction(nameof(Index));
            }
            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Action filter
        public async Task<IActionResult> Edit([FromRoute]int id ,UpdatePlanViewModel updatedPlan,CancellationToken ct )
        {
            if (!ModelState.IsValid) return View(updatedPlan);
            var result = await _planService.UpdatePlanAsync(id , updatedPlan, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan edited successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan failed to be edited");
                return View(updatedPlan);
            }
        }

        #endregion


        #region Toggle Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct) 
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failed to change plan status";

            return RedirectToAction(nameof(Index));
            
        
        }

        #endregion
    }
}
