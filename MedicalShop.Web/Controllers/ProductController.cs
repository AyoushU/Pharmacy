using MedicalShop.Application.DTOs.Products;
using MedicalShop.Application.Interfaces;
using MedicalShop.Web.ViewModels.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.OutputCaching;

namespace MedicalShop.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IProductUnitService _productUnitService;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService,
            IProductUnitService productUnitService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _productUnitService = productUnitService;
        }

        
        //  [OutputCache(Duration = 100)]
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
        {
            var products = await _productService.GetAllAsync(
                pageNumber, pageSize);

            return View(products);
        }
        //   [OutputCache(Duration =100)]
        [HttpGet]

        public async Task<IActionResult> Create()
        {

            // new comment added for create in product controller
            var model = new ProductCreateViewModel();
            model.UnitConversions.Add(new ProductUnitConversionCreateViewModel());

            await LoadCategoriesAsync(model);

            return View(model);
        }
        

        //public async Task<IActionResult> Create()
        //{
        //    var model = new ProductCreateViewModel()
        //    {
        //        BaseUnit = await _productUnitService.GetAllAsync(),
        //        Categories = await _categoryService.GetAllAsync()

        //    };
        //    return View(model);
        //}

        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model);
                return View(model);
            }

            try
            {
                var dto = new CreateProductDto
                {
                   // ProductCode = model.ProductCode,
                    ProductName = model.ProductName,
                    CommodityCode= model.CommodityCode,
                    CategoryId = model.CategoryId,
                    BaseUnitId     = model.BaseUnitId,
                    Manufacturer = model.Manufacturer,
                    BatchNumber = model.BatchNumber,
                    PurchasePrice = model.PurchasePrice,
                    SellingPrice = model.SellingPrice,
                    GSTPercentage = model.GSTPercentage,
                    Quantity = model.Quantity,
                    ReorderLevel = model.ReorderLevel,
                    ExpiryDate = model.ExpiryDate,
                    Description = model.Description,
                    Strength = model.Strength,
                    UnitConversions = model.UnitConversions
    .Where(x => x.UnitId > 0)
    .Select(x => new CreateProductUnitConversionDto
    {
        UnitId = x.UnitId,
        PackFormat = x.PackFormat
    })
    .ToList()

                };


                await _productService.CreateAsync(dto);

                TempData["Success"] = "Product created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                await LoadCategoriesAsync(model);

                return View(model);
            }
        }

        // load category in dropdown list option
        private async Task LoadCategoriesAsync(ProductCreateViewModel model)
        {
            var categories = await _categoryService.GetActiveAsync();
            var banuint = await _productUnitService.GetAllAsync();

            model.Categories = categories
                .Select(x => new SelectListItem
                {
                    Value = x.CategoryId.ToString(),
                    Text = x.CategoryName
                })
                .ToList();
        

           model.ProductUnits =  banuint
            .Select(x => new SelectListItem
            {
            Value = x.UnitId.ToString(),
            Text = x.UnitName
            })
        .ToList();
       }
        //End load category in dropdown list option

        
    }
}
