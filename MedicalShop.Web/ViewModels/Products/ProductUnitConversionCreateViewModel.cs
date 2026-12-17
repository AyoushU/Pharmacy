using System.ComponentModel.DataAnnotations;

namespace MedicalShop.Web.ViewModels.Products
{
    public class ProductUnitConversionCreateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a unit.")]
        public int UnitId { get; set; }

        [Required(ErrorMessage = "Pack format is required.")]
        [StringLength(30)]
        public string PackFormat { get; set; } = string.Empty;
    }
}
