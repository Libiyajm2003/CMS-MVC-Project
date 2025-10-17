namespace ClinicManagementSystem.Models
{
    public class Membership
    {
        public int MembershipId { get; set; }
        public string MembershipType { get; set; }
        public string MemberDescription { get; set; }
        public decimal InsuredAmount { get; set; }
        public bool IsActive { get; set; }
    }
}
