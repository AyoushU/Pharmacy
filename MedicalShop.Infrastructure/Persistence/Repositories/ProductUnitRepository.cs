using MedicalShop.Application.Interfaces;
using MedicalShop.Domain.Entities;
using MedicalShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MedicalShop.Infrastructure.Persistence.Repositories
{
    public class ProductUnitRepository : IProductUnitRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductUnitRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ProductUnit>> GetAllAsync()
        {
            return await _context.ProductUnits
                 .OrderBy(x => x.UnitName)
                 .ToListAsync();
        }

    }
}
