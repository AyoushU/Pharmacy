using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedicalShop.Web.ViewModels.Products
{
    public class ProductCreateViewModel : IValidatableObject
    {
        //[Required]
        //[StringLength(50)]
        //[Display(Name = "Product Code")]
        //public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        [StringLength(150)]
        [Display(Name = "HSN No.")]
        public string CommodityCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Please select a BaseUnit.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a baseunit.")]
        public int BaseUnitId { get; set; }
        [StringLength(50)]
        [Display(Name = "Strength")]
        public string? Strength { get; set; }

        public List<ProductUnitConversionCreateViewModel> UnitConversions
        { get; set; } = new();
        [Required(ErrorMessage = "Please select a Manufacturer.")]
        [Display(Name = "Manufacturer")]
        public string? Manufacturer { get; set; }
        [Required(ErrorMessage = "Please select a Manufacturer.")]
        [StringLength(50)]
        [Display(Name = "Batch Number")]
        public string? BatchNumber { get; set; }
        [Required(ErrorMessage = "Please select a PurchasePrice.")]
        [Display(Name = "PurchasePrice")]
        [Range(0, double.MaxValue, ErrorMessage = "Purchase price cannot be negative.")]
        public decimal PurchasePrice { get; set; }
        [Required(ErrorMessage = "Please select a SellingPrice.")]
        [Display(Name = "SellingPrice")]
        [Range(0, double.MaxValue, ErrorMessage = "Selling price cannot be negative.")]
        public decimal SellingPrice { get; set; }

        
        [Required]
        [Range(5, 30, ErrorMessage = "GST must be between 5 and 30.")]
        [Display(Name = "GSTPercentage")]
        public decimal GSTPercentage { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Quantity cannot be negative.")]
        public int Quantity { get; set; }
        [Required(ErrorMessage = "Please select a ReorderLevel.")]
        [Range(1, int.MaxValue, ErrorMessage = "Reorder level cannot be negative.")]
        public int ReorderLevel { get; set; }
        [Required]
        [Display(Name ="Please select date.")]
        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // Dropdown data
        public List<SelectListItem> Categories { get; set; } = new();
        public List<SelectListItem> ProductUnits { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(
           ValidationContext validationContext)
        {

            var duplicateUnits = UnitConversions
    .Where(x => x.UnitId > 0)
    .GroupBy(x => x.UnitId)
    .Any(g => g.Count() > 1);

            if (duplicateUnits)
            {
                yield return new ValidationResult(
                    "Duplicate packaging units are not allowed.",
                    new[] { nameof(UnitConversions) });
            }

            if (UnitConversions.Any(x => x.UnitId > 0 && x.UnitId == BaseUnitId))
            {
                yield return new ValidationResult(
                    "Base unit is already added automatically.",
                    new[] { nameof(UnitConversions) });
            }
            if (SellingPrice < PurchasePrice)
            {
                yield return new ValidationResult(
                    "Selling price cannot be less than purchase price.",
                    new[] { nameof(SellingPrice) });
            }

            if (ExpiryDate.HasValue &&
                ExpiryDate.Value.Date <= DateTime.Today)
            {
                yield return new ValidationResult(
                    "Expiry date must be a future date.",
                    new[] { nameof(ExpiryDate) });
            }
        }

    }
}
