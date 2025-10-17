namespace ClinicManagementSystem.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string MMRNumber { get; set; } = string.Empty;// Use this instead of "MMR"
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int? MembershipId { get; set; }
        public Membership? Membership { get; set; }
        public DateTime? DOB { get; set; }
        public bool IsActive { get; set; } = true;

        public bool IsVisited { get; set; }

    }
}