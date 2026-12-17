using MedicalShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Domain.Entities
{

    public class Product : BaseClass
    {
        public int ProductId { get; private set; }
       
       // public string ProductCode { get; private set; } = string.Empty;
        public string? CommodityCode { get; set; }
      
        public string ProductName { get; private set; } = string.Empty;

        public int CategoryId { get; private set; }

        public string? Manufacturer { get; private set; }

        public string? BatchNumber { get; private set; }

        public decimal PurchasePrice { get; private set; }

        public decimal SellingPrice { get; private set; }

        public decimal GSTPercentage { get; private set; }

        public int Quantity { get; private set; }

        public int ReorderLevel { get; private set; }

        public DateTime? ExpiryDate { get; private set; }

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime? ModifiedDate { get; private set; }

        public Category Category { get; private set; } = null!;
        public string? Strength { get; private set; }
        public int BaseUnitId { get; set; }

       public ProductUnit BaseUnit { get; set; } = null!;
        public ICollection<ProductUnitConversion> UnitConversions { get; set; }
    = new List<ProductUnitConversion>();

        private Product()
        {
        }

        public Product(
           // string productCode,
            string productName,
            string commodityCode,
            int categoryId,
            
            int baseUnitId,
            decimal purchasePrice,
            decimal sellingPrice,
            decimal gstPercentage,
            int quantity,
            int reorderLevel,
            string? manufacturer = null,
            string? batchNumber = null,
            DateTime? expiryDate = null,
            string? description = null,
            string? strength = null)
        {
           // ProductCode = productCode;
            ProductName = productName;
            CommodityCode = commodityCode;
            CategoryId = categoryId;
            BaseUnitId = baseUnitId;
            PurchasePrice = purchasePrice;
            SellingPrice = sellingPrice;
            GSTPercentage = gstPercentage;
            Quantity = quantity;
            ReorderLevel = reorderLevel;
            Manufacturer = manufacturer;
            BatchNumber = batchNumber;
            ExpiryDate = expiryDate;
            Description = description;
            Strength = strength;

            IsActive = true;
            CreatedDate = DateTime.UtcNow;
        }

        public void Update(
           // string productCode,
            string productName,
            string commodityCode,
            int categoryId,
            int baseUnitId,
            decimal purchasePrice,
            decimal sellingPrice,
            decimal gstPercentage,
            int quantity,
            int reorderLevel,
            string? manufacturer,
            string? batchNumber,
            DateTime? expiryDate,
            string? description,
             string? strength)
        {
           // ProductCode = productCode;
            ProductName = productName;
            CommodityCode= commodityCode;
            CategoryId = categoryId;
            BaseUnitId= baseUnitId;
            PurchasePrice = purchasePrice;
            SellingPrice = sellingPrice;
            GSTPercentage = gstPercentage;
            Quantity = quantity;
            ReorderLevel = reorderLevel;
            Manufacturer = manufacturer;
            BatchNumber = batchNumber;
            ExpiryDate = expiryDate;
            Description = description;
            Strength = strength;

            ModifiedDate = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            ModifiedDate = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            ModifiedDate = DateTime.UtcNow;
        }
    }
}
