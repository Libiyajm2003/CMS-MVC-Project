namespace ClinicManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? PatientMMR { get; set; }
        public DateTime AppointmentDate { get; set; } // Use instead of Date
        public string TimeSlot { get; set; }          // Use instead of Time
        public string? ConsultationType { get; set; }
        public string? DoctorName { get; set; }
        public int UserId { get; set; }
        public int TokenNo { get; set; }
        public bool IsVisited { get; set; }
        public bool IsActive { get; set; }
    }
}