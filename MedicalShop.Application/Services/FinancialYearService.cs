using MedicalShop.Application.DTOs.Categories;
using MedicalShop.Application.DTOs.FinancialYear;
using MedicalShop.Application.Interfaces;
using MedicalShop.Domain.Entities;

namespace MedicalShop.Application.Services
{
    public class FinancialYearService : IFinancialYearService
    {
        private readonly IFinancialRepository _financialRepository;
        public FinancialYearService(IFinancialRepository financialRepository)
        {
            _financialRepository = financialRepository;
        }
        public async Task AddAsync(FinancialYearDto dto)
        {

            var financial = new FinancialYear(
                dto.Name,
                dto.StartDate,
                dto.EndDate
                );

            await _financialRepository.AddAsync(financial);
            await _financialRepository.SaveChangesAsync();


        }

    }
    }
