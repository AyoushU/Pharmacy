using MedicalShop.Application.DTOs.Products;
using MedicalShop.Domain.Common;

namespace MedicalShop.Application.Interfaces
{

   

    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();
        Task<PagedResult<ProductDto>> GetAllAsync(int pageNumber, int pageSize);

        Task<ProductDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateProductDto dto);
    }
}
