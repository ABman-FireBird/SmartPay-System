namespace SmartPayAPI.Models
{
    public class Beneficiary
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string BeneficiaryMobile { get; set; } = string.Empty;
        public string OwnerMobile { get; set; } = string.Empty;
    }

}
