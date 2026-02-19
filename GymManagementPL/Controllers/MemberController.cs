using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class MemberController : Controller
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }
    #region Get All Members
    public ActionResult Index()
    {
        var members = _memberService.GetAllMembers();
        return View(members);
    }
    #endregion

    #region Get Member Data

    public ActionResult MemberDetails(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "Id Of The Member Can Not be 0 Or Negativa Number";
            return RedirectToAction(nameof(Index));
        }
        var Member = _memberService.GetMemberDetails(id);

        if (Member is null)
        {
            TempData["ErrorMessage"] = "Member Not Found";
            return RedirectToAction(nameof(Index));
        }


        return View(Member);

    }

    public ActionResult HealthRecordDetails(int id)
    {
        if (id <= 0)
        {
            TempData["ErrorMessage"] = "Id Of The Member Can Not be 0 Or Negativa Number";
            return RedirectToAction(nameof(Index));
        }
        var HealthRecord = _memberService.GetHealthRecordViewModelDetails(id);
        if (HealthRecord is null)
        {
            TempData["Error Message"] = "Health Record Not Found";
            return RedirectToAction(nameof(Index));
        }
        return View(HealthRecord);
    }


    #endregion

    #region Create Member

    public ActionResult Create()
    {
        return View();
    }

    [HttpPost]

    public ActionResult Create(CreateMemberViewModel CreatedMember)
    {
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError("DataInVaild", "Check Data And Missing Fields");
            return View(nameof(Create), CreatedMember);
        }

        bool Result = _memberService.CreateMember(CreatedMember);
        if (Result)
        {
            TempData["SuccessMessage"] = "Member Created Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Member Failed To Create, Check Phone And Email";
        }
        return RedirectToAction(nameof(Index));
    }
    #endregion

    #region Edit Member

    public ActionResult MemberEdit(int id)
    {
        if (id <= 0)
        {
            TempData["Erorr Message"] = "Id Of Member Can Not be 0 or Negaive Number";
            return RedirectToAction(nameof(Index));
        }

        var Member = _memberService.GetMemberToUpdate(id);
        if (Member is null)
        {
            TempData["Error Message"] = "Member Not Found";
            return RedirectToAction(nameof(Index));
        }
        return View(Member);
    }

    [HttpPost]
    public ActionResult MemberEdit([FromRoute] int id, MemberToUpdateViewModel MemberToEdit)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(MemberToEdit));
        }
        var Result = _memberService.UpdateMemberDetails(id, MemberToEdit);
        if (Result)
        {
            TempData["SuccessMessage"] = "Member Updated Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Member Failed To Update";
        }
        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region Delete Member

    public ActionResult Delete(int id)
    {
        if (id <= 0)
        {
            TempData["Erorr Message"] = "Id Of Member Can Not be 0 or Negaive Number";
            return RedirectToAction(nameof(Index));
        }

        var member = _memberService.GetMemberDetails(id);
        if (member is null)
        {
            TempData["ErorrMessage"] = "Member.Found";
            return RedirectToAction(nameof(Index));
        }
        ViewBag.MemberId = id;
        ViewBag.MemberName = member.Name;
        return View();

    }

    public ActionResult DeleteConfirmed([FromForm] int id)
    {
        var Result = _memberService.RemoveMember(id);
        if (Result)
        {
            TempData["SuccessMessage"] = "Member Deleted Successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Member Failed To Deleted";
        }
        return RedirectToAction(nameof(Index));
    }

    #endregion


}
