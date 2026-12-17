using MedicalShop.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace MedicalShop.Web.Controllers
{
    public class StockController : Controller
    {
        private readonly IStockService _stockService;

        public StockController(IStockService stockService)
        {
            _stockService = stockService;
        }
        [OutputCache(Duration = 100)]
        public async Task<IActionResult> Index()
        {
            var stock = await _stockService.GetAllStockListAsync();
            return View(stock);
        }
    }
}
