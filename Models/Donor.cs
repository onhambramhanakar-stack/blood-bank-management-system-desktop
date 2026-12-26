using System;

namespace BloodBankManagementSystem.Models
{
    public class Donor
    {
        public int DonorID { get; set; }
        public string DonorName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string ContactNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime LastDonationDate { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}