using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClinicManagementSystem.Models
{
    // Membership Model
    public class Membership
    {
        [Key]
        public int MembershipId { get; set; }

        [Required(ErrorMessage = "Membership Type is required")]
        [StringLength(50)]
        public string MembershipType { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MemberDescription { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Insured Amount must be non-negative")]
        public decimal InsuredAmount { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}