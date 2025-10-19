using ClinicManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ClinicManagementSystem.Controllers
{
    public class AppModalController : Controller
    {
        private readonly string _connectionString;

        public AppModalController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        // Main Index page
        public IActionResult Index()
        {
            // This page will load the appointment modal via AJAX
            return View();
        }

        // Load Appointment Modal Partial
        public IActionResult GetAppointmentModal()
        {
            return PartialView("_AppointmentModalPartial");
        }

        // Book Appointment (Modal POST)
        [HttpPost]
        public IActionResult BookAppointment(Appointment model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data");

            // Only allow booking for today or tomorrow
            if (model.AppointmentDate.Date < DateTime.Today || model.AppointmentDate.Date > DateTime.Today.AddDays(1))
            {
                return Json(new { success = false, message = "Appointment can only be booked for today or tomorrow." });
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddAppointment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientMMR", model.PatientMMR);
                    cmd.Parameters.AddWithValue("@DoctorId", model.DoctorId);
                    cmd.Parameters.AddWithValue("@AppointmentDate", model.AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlot", model.TimeSlot);
                    cmd.Parameters.AddWithValue("@ConsultationType", model.ConsultationType);
                    cmd.Parameters.AddWithValue("@UserId", model.UserId);

                    SqlParameter appIdParam = new SqlParameter("@AppointmentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter tokenParam = new SqlParameter("@TokenNo", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(appIdParam);
                    cmd.Parameters.Add(tokenParam);

                    cmd.ExecuteNonQuery();
                    int token = (int)tokenParam.Value;

                    return Json(new { success = true, message = $"Appointment booked successfully. Token No: {token}" });
                }
            }
        }

        // Optional: You can add more CRUD operations here later, like EditAppointment or DeleteAppointment
    }
}
