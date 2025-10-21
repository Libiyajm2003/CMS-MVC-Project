using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicManagementSystem.Models
{
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }

        [StringLength(10)]
        public string MMRNumber { get; set; } = string.Empty; // auto-generated, read-only

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(50, ErrorMessage = "Full Name cannot be longer than 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full Name can only contain letters and spaces")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [NotMapped]
        public int Age
        {
            get
            {
                if (DOB.HasValue)
                {
                    var today = DateTime.Today;
                    int age = today.Year - DOB.Value.Year;
                    if (DOB.Value.Date > today.AddYears(-age)) age--;
                    return age;
                }
                return 0;
            }
        }
        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone must be exactly 10 digits")]
        public string Phone { get; set; } = string.Empty;


        [StringLength(250)]
        public string? Address { get; set; }

        [StringLength(50)]
        public string? Membership { get; set; } // Silver, Gold, etc. optional

        // Add this property to link to DB
        public int? MembershipId { get; set; }

        public bool IsActive { get; set; } = true;

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime? DOB { get; set; }
    }
}
