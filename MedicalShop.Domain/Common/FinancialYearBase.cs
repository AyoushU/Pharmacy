using MedicalShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace MedicalShop.Domain.Common
{
   
    public abstract class FinancialYearBase
    {
        public int FinancialYearId { get; set; }

        public FinancialYear FinancialYear { get; set; } = null!;
    }
}
