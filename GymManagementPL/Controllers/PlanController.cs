using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers;

[Authorize]
public class PlanController : Controller
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }
    // Index => Get All Data 
    public ActionResult Index()
    {
        var Plans = _planService.GetAllPlans();
        return View(Plans);
    }

    public ActionResult Details(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "Invaild Plan Id";
            return RedirectToAction(nameof(Index));
        }
        var Plan = _planService.GetPlanById(id);
        if (Plan is null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(Plan);
    }

    // Get : Edit
    public ActionResult Edit(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "Invaild Plan Id";
            return RedirectToAction(nameof(Index));
        }
        var Plan = _planService.GetPlanToUpdate(id);
        if (Plan is null)
        {
            TempData["ErrorMessage"] = "Plan Can Not be Updated";
            return RedirectToAction(nameof(Index));
        }

        return View(Plan);

    }

    [HttpPost]
    public ActionResult Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("Wrong Data", "Check The Vaildation");
            return View(UpdatedPlan);
        }
        var result = _planService.UpdatePlan(id, UpdatedPlan);
        if (result)
        {
            TempData["SuccessMessage"] = "Plan Updated Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Plan Vaild To Update";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public ActionResult Activate(int id)
    {
        var Result = _planService.ToggleStatus(id);
        if (Result)
        {
            TempData["SuccessMessage"] = "Plan Status Changed";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed To Change Plan Status";
        }

        return RedirectToAction(nameof(Index));
    }
}
