using System;
using System.Collections.Generic;
using System.Text;

namespace MedicalShop.Application.DTOs.Profile
{
    public class ProfileDto
    {
        public string CompanyName { get; set; } = string.Empty;
        public string GSTIN { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? State { get; set; }
        public string? StateCode { get; set; }
        public string? City { get; set; }
        public int? Pincode { get; set; }
        public int Phone { get; set; }
    }
}
