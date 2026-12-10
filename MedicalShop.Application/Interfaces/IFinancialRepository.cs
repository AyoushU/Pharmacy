using MedicalShop.Domain.Entities;

namespace MedicalShop.Application.Interfaces
{
    public interface IFinancialRepository
    {

        Task AddAsync(FinancialYear financialYear);
        Task <List<FinancialYear>> GetAllYearAsync();
        //Task GetActiveAsync(FinancialYear dto);
        Task SaveChangesAsync();
    }
}
