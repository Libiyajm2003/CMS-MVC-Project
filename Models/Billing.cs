using System;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.Models
{
    public class Billing
    {
        [Key]
        public int BillId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        [StringLength(10)]
        public string PatientMMR { get; set; } = string.Empty;

        [Required]
        public int DoctorId { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ConsultationFee { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal MedicineCharges { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal LabCharges { get; set; } = 0;

        [Range(0, double.MaxValue)]
        public decimal TotalAmount
        {
            get
            {
                return ConsultationFee + MedicineCharges + LabCharges;
            }
        }

        [DataType(DataType.DateTime)]
        public DateTime BillDate { get; set; } = DateTime.Now;

        public bool IsPaid { get; set; } = false;
    }
}
