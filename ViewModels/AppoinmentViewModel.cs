namespace ClinicManagementSystem.ViewModels
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public int? PatientId { get; set; }
        public string? PatientName { get; set; }
        public string? PatientMMR { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? TimeSlot { get; set; }
        public string? ConsultationType { get; set; }
        public string? DoctorName { get; set; }
        public int TokenNo { get; set; }
        public int? UserId { get; set; }
        public bool IsActive { get; set; }
        public bool IsVisited { get; set; }
    }
}


