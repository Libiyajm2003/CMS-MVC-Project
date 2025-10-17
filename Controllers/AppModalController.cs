using ClinicManagementSystem.Models;
using ClinicManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ClinicManagementSystem.Controllers
{
    public class AppModalController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IReceptionistService _receptionistService;

        public AppModalController(IAppointmentService appointmentService, IReceptionistService receptionistService)
        {
            _appointmentService = appointmentService;
            _receptionistService = receptionistService;
        }

        // GET: List all appointments
        public IActionResult Index()
        {
            var appointments = _appointmentService.GetAllAppointments();
            return View(appointments);
        }

        // GET: Book Appointment Modal
        public IActionResult BookAppointmentModal()
        {
            var patients = _receptionistService.GetAllPatients();
            ViewBag.Patients = patients;
            return PartialView("_BookAppointmentModal");
        }

        // POST: Book Appointment
        [HttpPost]
        public IActionResult BookAppointment(Appointment model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int token = _appointmentService.BookAppointment(model);
                    return Json(new { success = true, token });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = ex.Message });
                }
            }
            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors) });
        }

        // GET: View Appointments by Patient MMR
        public IActionResult GetAppointmentsByPatient(string mmr)
        {
            var appointments = _appointmentService.GetAppointmentsByPatientMMR(mmr);
            return PartialView("_AppointmentsList", appointments);
        }
    }
}
