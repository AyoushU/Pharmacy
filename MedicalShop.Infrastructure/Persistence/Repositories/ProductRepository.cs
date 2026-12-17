using MedicalShop.Application.Interfaces;
using MedicalShop.Domain.Entities;
using MedicalShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace MedicalShop.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var products = await _context.Products
                         .Include(x => x.Category)
                         .OrderBy(x => x.ProductId)
                         .ToListAsync();

            return products;

        }
        public async Task<(List<Product> Products, int TotalRecords)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Products
                .AsNoTracking();

            var totalRecords = await query.CountAsync();

            var products = await query
                .Include(x => x.Category)
                .OrderByDescending(x => x.ProductId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, totalRecords);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x =>
                    x.ProductId == id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task<bool> ProductCodeExistsAsync(string productCode)
        {
            return await _context.Products
                .AnyAsync(x =>
                    x.ProductName == productCode
                    );
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<int> GetTotalProductsCountAsync()
        {
            return await _context.Products.CountAsync();
        }
    }
}
