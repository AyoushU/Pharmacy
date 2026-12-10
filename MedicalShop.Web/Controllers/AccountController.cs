using MedicalShop.Application.Interfaces;
using MedicalShop.Application.Services;
using MedicalShop.Infrastructure.Identity;
using MedicalShop.Web.ViewModels.Account;
using MedicalShop.Web.ViewModels.FinancialYear;
using MedicalShop.Web.ViewModels.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MedicalShop.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IFinancialRepository _financialRepository;

        public AccountController(SignInManager<ApplicationUser> signInManager, IFinancialRepository financialRepository)
        {
            _signInManager = signInManager;
            _financialRepository = financialRepository;
        }


        //[AllowAnonymous]
        //[HttpGet]
        //public async Task<IActionResult> Login(string? returnUrl = null)
        //{

        //    //var model = new LoginViewModel();

        //    //await LoadDropYearAsync(model);
        //    ViewData["ReturnUrl"] = returnUrl;
        //    return View();
        //}
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            var model = new LoginViewModel();
            
            ViewData["ReturnUrl"] = returnUrl;
            await LoadDropYearAsync(model);
            return View(model);
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model,string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropYearAsync(model);
                return View(model);
            }

            // Validate selected Financial Year
            var years = await _financialRepository.GetAllYearAsync();

            var selectedYear = years
                .FirstOrDefault(x => x.Id == model.FinancialYearId);

            if (selectedYear == null)
            {
                ModelState.AddModelError(
                    "FinancialYearId",
                    "Please select a valid Financial Year.");

                await LoadDropYearAsync(model);
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                HttpContext.Session.SetInt32(
       "FinancialYearId", selectedYear.Id);

                HttpContext.Session.SetString(
                    "FinancialYearName", selectedYear.Name);

                // Store selected Financial Year
                HttpContext.Session.SetInt32(
                    "FinancialYearId",
                    selectedYear.Id);

                if (!string.IsNullOrEmpty(returnUrl) &&
                    Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Account temporarily locked. Please try again later.");
            }
            else
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email or password.");
            }

            await LoadDropYearAsync(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [Authorize]
        [HttpGet]
        public IActionResult KeepAlive()
        {
            return NoContent();
        }

        // load category in dropdown list option
        private async Task LoadDropYearAsync(LoginViewModel model)
        {
            var year = await _financialRepository.GetAllYearAsync();


            model.FinancialYears = year
                .OrderByDescending(x => x.StartDate)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name

                })
                .ToList();
        }
        //End load category in dropdown list option
    }
}