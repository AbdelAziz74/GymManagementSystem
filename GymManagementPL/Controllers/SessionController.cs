using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers;

[Authorize]
public class SessionController : Controller
{
    private readonly ISessionService _sessionService;

    public SessionController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    // Get All Sessions 
    public IActionResult Index()
    {
        var Sessions = _sessionService.GetAllSessions();
        return View(Sessions);
    }

    // Session Details
    public ActionResult Details(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "InVaild Session Id";
            return RedirectToAction(nameof(Index));
        }
        var Session = _sessionService.GetSessionById(id);
        if (Session is null)
        {
            TempData["ErrorMessage"] = "Session Not Found";
            return RedirectToAction(nameof(Index));
        }
        return View(Session);
    }

    public ActionResult Create()
    {
        LoadDropDownForCategories();
        LoadDropDownForTrainers();
        return View();
    }

    [HttpPost]
    public ActionResult Create(CreateSessionViewModel CreatedSession)
    {
        if (!ModelState.IsValid)
        {
            LoadDropDownForCategories();
            LoadDropDownForTrainers();
            return View(CreatedSession);
        }

        var result = _sessionService.CreateSession(CreatedSession);
        if (result)
        {
            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = "Failed To Create Session";
            LoadDropDownForCategories();
            LoadDropDownForTrainers();
            return View(CreatedSession);
        }
    }

    public ActionResult Edit(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "InVailed Id";
            return RedirectToAction(nameof(Index));
        }
        var session = _sessionService.GetSessionToUpdate(id);
        if (session is null)
        {
            TempData["ErrorMessage"] = "Session Can Not be Updated";
            return RedirectToAction(nameof(Index));
        }
        LoadDropDownForTrainers();
        return View(session);
    }
    [HttpPost]
    public ActionResult Edit([FromRoute] int id, UpdateSessionViewModel updatedSession)
    {
        if (!ModelState.IsValid)
        {
            LoadDropDownForTrainers();
            return View(updatedSession);
        }
        var result = _sessionService.UpdatedSession(updatedSession, id);
        if (result)
        {
            TempData["SuccessMessage"] = "Session Updated";
        }
        else
        {
            TempData["ErrorMessage"] = "Session Failed To Updated";
        }

        return RedirectToAction(nameof(Index));
    }

    public ActionResult Delete(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "InVailed Session Id";
            return RedirectToAction(nameof(Index));
        }
        var session = _sessionService.GetSessionById(id);
        if (session is null)
        {
            TempData["ErrorMessage"] = "Session Not Found";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.SessionId = session.Id;
        return View(session);
    }

    [HttpPost]

    public ActionResult DeleteConfirmed(int id)
    {
        var result = _sessionService.RemoveSession(id);
        if (result)
        {
            TempData["SuccessMessage"] = "Session Deleted";
        }
        else
        {
            TempData["ErrorMessage"] = "session Can Not be Deleted";
        }
        return RedirectToAction(nameof(Index));
    }

    #region Helper

    private void LoadDropDownForCategories()
    {
        var Categories = _sessionService.GetCategoryForDropDown();
        ViewBag.Categories = new SelectList(Categories, "Id", "Name");
    }

    private void LoadDropDownForTrainers()
    {
        var Trainers = _sessionService.GetTrainerForDropDown();
        ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
    }

    #endregion
}
