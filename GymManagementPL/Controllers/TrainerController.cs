using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers;

[Authorize(Roles = "SuperAdmin")]

public class TrainerController : Controller
{
    private readonly ITrainerService _trainerService;

    public TrainerController(ITrainerService trainerService)
    {
        _trainerService = trainerService;
    }
    public IActionResult Index()
    {

        var Trainers = _trainerService.GetAllTrainers();
        return View(Trainers);
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public ActionResult CreateTrainer(CreateTrainerViewModel CreatedTrainer)
    {

        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("DataInValid", "Check Data And The Missing Fields");
            return View(nameof(Create), CreatedTrainer);

        }

        bool result = _trainerService.CreateTrainer(CreatedTrainer);

        if (result)
        {
            TempData["SuccessMassage"] = "Trainer Created Successfully";
        }
        else
        {
            TempData["ErrorMassage"] = " Can Not Create This Trainer";

        }


        return RedirectToAction(nameof(Index));


    }


    public ActionResult Edit(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMassage"] = " The Id Can Not Be Zero Or Negative Number ";
            return RedirectToAction(nameof(Index));
        }
        var Trainer = _trainerService.GetTrainerToUpdate(id);
        if (Trainer is null)
        {
            TempData["ErrorMassage"] = " Trainer Not Found ";
            return RedirectToAction(nameof(Index));
        }

        return View(Trainer);



    }

    [HttpPost]
    public ActionResult Edit([FromRoute] int id, TrainerToUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("Wrong Data", "InValid Data ");
            return View(model);
        }

        var Result = _trainerService.UpdateTrainerDetails(model, id);
        if (Result)
        {
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Trainer Failed To Update";
        }
        return RedirectToAction(nameof(Index));



    }

    public ActionResult TrainerDetails(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMassage"] = " The Id Can Not Be Zero Or Negative Number ";
            return RedirectToAction(nameof(Index));
        }
        var Trainer = _trainerService.GetTrainerDetails(id);
        if (Trainer is null)
        {
            TempData["ErrorMassage"] = " Trainer Not Found ";
            return RedirectToAction(nameof(Index));
        }

        return View(Trainer);

    }


    public ActionResult Delete([FromRoute] int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMassage"] = " The Id Can Not Be Zero Or Negative Number ";
            return RedirectToAction(nameof(Index));
        }
        var Trainer = _trainerService.GetTrainerDetails(id);
        if (Trainer is null)
        {
            TempData["ErrorMassage"] = " Trainer Not Found ";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.TrainerId = id;
        return View();

    }


    public ActionResult DeleteConfirmed([FromForm] int id)
    {

        bool Result = _trainerService.RemoveTrainer(id);
        if (Result)
        {
            TempData["SuccessMassage"] = " Delete Trainer Successfully ";
        }
        else
        {
            TempData["ErrorMassage"] = " Trainer Feild To Delete ";
        }
        return RedirectToAction(nameof(Index));

    }
}
