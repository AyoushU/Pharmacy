using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Domain.Entities
{
    public class FinancialYear
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
       public bool IsActive { get; set; }
       public  bool IsClose { get; set; }


        private FinancialYear()
        {
        }

        public FinancialYear(
            string name,
             DateTime startDate,
            DateTime endDate

            )
        {
            Name = name;
            StartDate = startDate;
            EndDate = endDate;
            IsActive = true;
        }

    }
}
