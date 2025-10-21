using ClinicManagementSystem.Models;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ClinicManagementSystem.Controllers
{
    public class AppModalController : Controller
    {
        private readonly IAppointmentService _appointmentService;

        public AppModalController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        // Show all appointments
        public IActionResult Index()
        {
            var appointments = _appointmentService.GetAppointments();
            return View(appointments);
        }

        // Show form to add appointment
        public IActionResult Add(int patientId)
        {
            // If you want, you can pass patient info to prefill form
            ViewBag.PatientId = patientId;
            return View();
        }

        [HttpPost]
        public IActionResult Add(Appointment model)
        {
            if (ModelState.IsValid)
            {
                _appointmentService.AddAppointment(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // Edit appointment
        public IActionResult Edit(int id)
        {
            var appointment = _appointmentService.GetAppointmentById(id);
            if (appointment == null) return NotFound();
            return View(appointment);
        }

        [HttpPost]
        public IActionResult Edit(Appointment model)
        {
            if (ModelState.IsValid)
            {
                _appointmentService.UpdateAppointment(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // Delete appointment
        public IActionResult Delete(int id)
        {
            _appointmentService.DeleteAppointment(id);
            return RedirectToAction("Index");
        }
    }
}
