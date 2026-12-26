using System;

namespace BloodBankManagementSystem.Models
{
    public class PatientRequest
    {
        public int RequestID { get; set; }
        public string PatientName { get; set; }
        public int Age { get; set; }
        public string BloodGroup { get; set; }
        public int UnitsRequired { get; set; }
        public int HospitalID { get; set; }
        public string HospitalName { get; set; }
        public DateTime RequestDate { get; set; }
        public string Status { get; set; }
    }
}