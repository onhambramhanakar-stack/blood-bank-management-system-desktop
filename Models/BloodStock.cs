namespace BloodBankManagementSystem.Models
{
    public class BloodStock
    {
        public int StockID { get; set; }
        public string BloodGroup { get; set; }
        public int UnitsAvailable { get; set; }
        public System.DateTime LastUpdated { get; set; }
    }
}