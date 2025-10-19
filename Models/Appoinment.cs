using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int TokenNo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [StringLength(50)]
        public string TimeSlot { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ConsultationType { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string PatientMMR { get; set; } = string.Empty;

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public int UserId { get; set; } // Receptionist/User

        public bool IsVisited { get; set; } = false;
        public bool IsActive { get; set; } = true;
    }

}
