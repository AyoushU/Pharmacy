
using Microsoft.AspNetCore.Mvc.Rendering;
namespace MedicalShop.Web.ViewModels.FinancialYear
{
    public class FinancialYearViewModel
    {
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
        public bool IsClose { get; set; }

        public List<SelectListItem> FinancialYears { get; set; }
           = new();
    }
}
