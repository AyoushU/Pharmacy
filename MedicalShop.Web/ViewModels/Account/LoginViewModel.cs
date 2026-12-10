using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedicalShop.Web.ViewModels.Account
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required(ErrorMessage ="Please Select current year.")]
        // public int FinancialYearId { get; set; }
        public int FinancialYearId { get; set; }
        public bool RememberMe { get; set; }
        public List<SelectListItem> FinancialYears { get; set; }
          = new();
    }
}