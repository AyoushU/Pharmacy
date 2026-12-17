using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Domain.Entities
{
    public class ProductUnitConversion
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int UnitId { get; set; }

        public string PackFormat { get; set; } = string.Empty;

        public decimal ConversionFactor { get; set; }

        public Product Product { get; set; } = null!;

        public ProductUnit Unit { get; set; } = null!;
    }
}
