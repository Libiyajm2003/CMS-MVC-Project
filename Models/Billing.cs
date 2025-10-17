namespace ClinicManagementSystem.Models
{
    public class Billing
    {
        public int BillId { get; set; }
        public int AppointmentId { get; set; }
        public string PatientMMR { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public decimal ConsultationFee { get; set; }
        public decimal MedicineCharges { get; set; }
        public decimal LabCharges { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BillDate { get; set; } = DateTime.Now;
        public bool IsPaid { get; set; } = false;
    }
}
