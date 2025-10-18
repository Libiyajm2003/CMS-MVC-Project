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

        // Index - show all patients
        public IActionResult Index()
        {
            var patients = _patientService.GetAllPatients();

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

            ViewBag.Memberships = _membershipService.GetAllMemberships();
            return View(patientVMs);
        }

        // Add patient
        [HttpPost]
        public JsonResult AddPatient(PatientViewModel model)
        {
            try
            {
                var patient = new Patient
                {
                    FullName = model.FullName,
                    Gender = model.Gender,
                    Age = model.Age,
                    Phone = model.Phone,
                    DOB = model.DOB,
                    Address = model.Address,
                    MembershipId = model.MembershipId,
                    IsActive = model.IsActive
                };

                var mmr = _patientService.AddPatient(patient); // returns MMR number
                return Json(new { success = true, mmr });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Get patient for edit
        public IActionResult EditPatient(int id)
        {
            var patient = _patientService.GetPatientById(id);
            if (patient == null)
                return Json(new { success = false, message = "Patient not found" });

            return Json(new
            {
                success = true,
                PatientId = patient.PatientId,
                FullName = patient.FullName,
                Gender = patient.Gender,
                Age = patient.Age,
                Phone = patient.Phone,
                DOB = patient.DOB.HasValue ? patient.DOB.Value.ToString("yyyy-MM-dd") : "",
                Address = patient.Address,
                MembershipId = patient.MembershipId,
                MMRNumber = patient.MMRNumber,
                IsActive = patient.IsActive
            });
        }

        // Update patient
        [HttpPost]
        public JsonResult UpdatePatient(PatientViewModel model)
        {
            try
            {
                var patient = _patientService.GetPatientById(model.PatientId);
                if (patient == null) return Json(new { success = false, message = "Patient not found" });

                patient.FullName = model.FullName;
                patient.Gender = model.Gender;
                patient.Age = model.Age;
                patient.Phone = model.Phone;
                patient.DOB = model.DOB;
                patient.Address = model.Address;
                patient.MembershipId = model.MembershipId;
                patient.IsActive = model.IsActive;

                _patientService.EditPatient(patient);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Delete patient
        [HttpPost]
        public JsonResult DeletePatient(int patientId)
        {
            try
            {
                var patient = _patientService.GetPatientById(patientId);
                if (patient == null) return Json(new { success = false, message = "Patient not found" });

                _patientService.DeletePatient(patientId);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
