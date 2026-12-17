using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.DTOs.Products
{
    public class CreateProductUnitConversionDto
    {
        public int UnitId { get; set; }
        public string PackFormat { get; set; } = string.Empty;

    }
}
