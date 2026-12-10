using MedicalShop.Application.DTOs.FinancialYear;
using MedicalShop.Application.DTOs.Products;
using MedicalShop.Application.Interfaces;
using MedicalShop.Application.Services;
using MedicalShop.Web.ViewModels.FinancialYear;
using MedicalShop.Web.ViewModels.Products;
using Microsoft.AspNetCore.Mvc;

namespace MedicalShop.Web.Controllers
{
    public class FinancialYearController : Controller
    {
        private readonly IFinancialYearService _financialYearService;

        public FinancialYearController(IFinancialYearService financialYearService)
        {
            _financialYearService=financialYearService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // new comment added for create in product controller
            var model = new FinancialYearViewModel();

            return View(model);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FinancialYearViewModel model)
        {

            try
            {
                var dto = new FinancialYearDto
                {
                    Name = model.Name,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate
                    
                };

                await _financialYearService.AddAsync(dto);

                TempData["Success"] = "Year created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                return View(model);
            }
        }

    }
}
