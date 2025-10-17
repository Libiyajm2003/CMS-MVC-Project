using ClinicManagementSystem.Models;
using ClinicManagementSystem.Services;
using ClinicManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    public class RecepModalController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IMembershipService _membershipService;

        public RecepModalController(IPatientService patientService, IMembershipService membershipService)
        {
            _patientService = patientService;
            _membershipService = membershipService;
        }

        public IActionResult Index()
        {
            // Get all patients
            var patients = _patientService.GetAllPatients();

            // Map to PatientViewModel
            var patientVMs = patients.Select(p => new PatientViewModel
            {
                PatientId = p.PatientId,
                MMRNumber = p.MMRNumber,
                FullName = p.FullName,
                Gender = p.Gender,
                Age = p.Age,
                Phone = p.Phone,
                Address = p.Address,
                MembershipId = p.MembershipId,
                MembershipType = p.MembershipId != null
                                 ? _membershipService.GetMembershipById(p.MembershipId.Value)?.MembershipType
                                 : null,
                DOB = p.DOB,
                IsActive = p.IsActive
            }).ToList();

            // **Add memberships for the dropdown**
            ViewBag.Memberships = _membershipService.GetAllMemberships();

            // Pass to view
            return View(patientVMs);
        }

    }
}
