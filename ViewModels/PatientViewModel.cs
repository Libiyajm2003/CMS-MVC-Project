namespace ClinicManagementSystem.ViewModels
{
    public class PatientViewModel
    {
        public int PatientId { get; set; }
        public string MMRNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string VisitedStatus { get; set; } = "Not Visited";

        public int? MembershipId { get; set; }
        public string? MembershipType { get; set; }
        public DateTime? DOB { get; set; }
        public bool IsActive { get; set; }
    }
}
