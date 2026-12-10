using MedicalShop.Application.Interfaces;
using MedicalShop.Domain.Entities;
using MedicalShop.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Infrastructure.Persistence.Repositories
{
    public class FinancialRepository : IFinancialRepository
    {
        private readonly ApplicationDbContext _context;

        public FinancialRepository(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }
        public async Task AddAsync(FinancialYear financialYear)
        {
            await _context.FinancialYears.AddAsync(financialYear);
        }

        public Task GetActiveAsync(FinancialYear dto)
        {
            throw new NotImplementedException();
        }

        public async Task<List<FinancialYear>> GetAllYearAsync()
        {
            return await _context.FinancialYears.OrderByDescending(x=> x.StartDate).ToListAsync();
        }

        //public async Task GetActiveAsync(FinancialYear dto)
        //{
        //    await _context.FinancialYears.GetAllAsync()
        //}

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
