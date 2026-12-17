using MedicalShop.Application.DTOs.Categories;
using MedicalShop.Application.DTOs.Products;
using MedicalShop.Application.DTOs.ProductUnit;
using MedicalShop.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.Services
{
    public class ProductUnitService : IProductUnitService
    {
        private readonly IProductUnitRepository _repository;

        public ProductUnitService(IProductUnitRepository repository)
        {
            _repository = repository;
        }
        public async Task<IEnumerable<ProductUnitDto>> GetAllAsync()
        {
            var productunit = await _repository.GetAllAsync();

            return productunit.Select(x => new ProductUnitDto
            {
                UnitId = x.UnitId,
                UnitName = x.UnitName
            }).ToList();
        }
    }
}
