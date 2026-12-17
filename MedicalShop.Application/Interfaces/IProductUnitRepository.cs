using MedicalShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.Interfaces
{
    public interface IProductUnitRepository
    {
        Task<List<ProductUnit>> GetAllAsync();
    }
}
