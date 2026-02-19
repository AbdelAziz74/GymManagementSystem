using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.LoginViewModels;
using GymManagementDAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(IAccountService accountService, SignInManager<ApplicationUser> signInManager)
    {
        _accountService = accountService;
        _signInManager = signInManager;
    }

    public ActionResult Login()
    { return View(); }

    [HttpPost]
    public ActionResult Login(LoginViewModel loginViewModel)
    {
        if (!ModelState.IsValid)
            return View(loginViewModel);
        var User = _accountService.ValidateUser(loginViewModel);
        if (User is null)
        {
            ModelState.AddModelError("InvalidLogin", "Invaild Email Or Password");
            return View(loginViewModel);
        }

        var Result = _signInManager.PasswordSignInAsync(User, loginViewModel.Password, loginViewModel.RememberMe, false).Result;
        if (Result.IsNotAllowed)
            ModelState.AddModelError("InvalidLogin", "Your Account Is Not Allowed");
        if (Result.IsLockedOut)
            ModelState.AddModelError("InvalidLogin", "Your Account Is Locked Out");
        if (Result.Succeeded)
            return RedirectToAction("Index", "Home");
        return View(loginViewModel);

    }

    [HttpPost]
    public ActionResult LogOut()
    {
        _signInManager.SignOutAsync().GetAwaiter().GetResult();
        return RedirectToAction(nameof(Login));
    }

    public ActionResult AccessDenied()
    {
        return View();
    }

}
