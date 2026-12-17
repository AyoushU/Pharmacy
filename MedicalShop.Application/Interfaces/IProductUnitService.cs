
using MedicalShop.Application.DTOs.ProductUnit;

namespace MedicalShop.Application.Interfaces
{
    public interface IProductUnitService
    {
        Task<IEnumerable<ProductUnitDto>> GetAllAsync();
    }
}
