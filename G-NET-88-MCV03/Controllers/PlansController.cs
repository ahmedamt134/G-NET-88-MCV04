using G;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Classes;
using GymManagementSystemG02.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Security.Cryptography;

namespace GymManagementSystemG02.Controllers
{
    public class PlansController : Controller
    {
        
        private readonly IPlanService _planService;


        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var planviewModel = await _planService.GetAllPlansAsync();

            return View(planviewModel);


        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id ,UpdatePlanViewModel updatePlan ,CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id);
            if (plan is null ) 
            {
                TempData["ErrorMassage"] = "This plan can't be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
            
        }


        public async Task<IActionResult> Edit([FromRoute]int id,Plan UpdatePlan ,CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(UpdatePlan);


            var result = await _planService.UpdatePlanAsync(id,UpdatePlan,ct);

            if(!result) 
            {
            
                TempData["ErrorMessage"] = "plan failed to update";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "plan update Successfully.";
            return RedirectToAction(nameof(Index));


            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed";
            else
                TempData["ErrorMessage"] = "Failed to Change Plan Status";

            return RedirectToAction(nameof(Index));
            return RedirectToAction(nameof(Index));
        }

    }
}
