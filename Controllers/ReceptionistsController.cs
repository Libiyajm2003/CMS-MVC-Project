using ClinicManagementSystem.Services;
using ClinicManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.Controllers
{
    public class ReceptionistsController : Controller
    {
        private readonly IReceptionistService _receptionistService;

        public ReceptionistsController(IReceptionistService receptionistService)
        {
            _receptionistService = receptionistService;
        }

        // Patient List
        public IActionResult PatientList()
        {
            var patients = _receptionistService.GetAllPatients();
            return View(patients);
        }

        // Register Patient
        public IActionResult RegisterPatient() => View();

        [HttpPost]
        public IActionResult RegisterPatient(PatientViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            _receptionistService.AddPatient(model.FullName, model.Gender, model.Age, model.Phone, model.Address, model.MembershipId, model.DOB, out string mmr);
            TempData["MMR"] = mmr;
            return RedirectToAction("PatientList");
        }

        // Edit Patient
        public IActionResult EditPatient(int id)
        {
            var patient = _receptionistService.GetPatientById(id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        [HttpPost]
        public IActionResult EditPatient(PatientViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            _receptionistService.EditPatient(model);
            return RedirectToAction("PatientList");
        }

        // Delete Patient
        public IActionResult DeletePatient(int id)
        {
            _receptionistService.DeletePatient(id);
            return RedirectToAction("PatientList");
        }
    }
}
