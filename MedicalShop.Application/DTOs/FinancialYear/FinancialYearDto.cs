using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.DTOs.FinancialYear
{
    public class FinancialYearDto
    {
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
        public bool IsClose { get; set; }
    }
}
