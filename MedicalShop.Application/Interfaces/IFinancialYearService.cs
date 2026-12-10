using MedicalShop.Application.DTOs.FinancialYear;
using MedicalShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.Interfaces
{
    public interface IFinancialYearService
    {
        Task AddAsync(FinancialYearDto dto);
    }
}
