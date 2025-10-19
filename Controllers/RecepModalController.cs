using ClinicManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ClinicManagementSystem.Controllers
{
    public class RecepModalController : Controller
    {
        private readonly string _connectionString;

        public RecepModalController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        // Index page - initial patient list
        public IActionResult Index()
        {
            var patients = GetAllPatients();
            return View(patients);
        }

        // Return partial patient table (AJAX search)
        public IActionResult GetPatients(string search)
        {
            List<Patient> patients;
            if (!string.IsNullOrWhiteSpace(search))
                patients = SearchPatients(search);
            else
                patients = GetAllPatients();

            // Return JSON
            return Json(patients.Select(p => new {
                p.PatientId,
                p.MMRNumber,
                p.FullName,
                p.Gender,
                p.DOB,
                p.Phone,
                p.Address,
                p.Membership
            }));
        }


        // Get single patient by ID (JSON)
        [HttpGet]
        public IActionResult GetPatientById(int id)
        {
            var patient = GetAllPatients().FirstOrDefault(p => p.PatientId == id);
            if (patient == null) return NotFound();
            return Json(patient);
        }

        // Add Patient
        [HttpPost]
        public IActionResult AddPatient([FromBody] Patient model)
        {
            if (!ModelState.IsValid) return BadRequest("Invalid data");

            int? memId = null;
            if (!string.IsNullOrWhiteSpace(model.Membership))
                memId = GetMembershipIdByName(model.Membership);

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FullName", model.FullName);
                    cmd.Parameters.AddWithValue("@Gender", model.Gender);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone ?? "");
                    cmd.Parameters.AddWithValue("@Address", model.Address ?? "");
                    cmd.Parameters.AddWithValue("@MembershipId", memId.HasValue ? (object)memId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@DOB", model.DOB.HasValue ? (object)model.DOB.Value : DBNull.Value);

                    SqlParameter mmrParam = new SqlParameter("@MMRNumber", SqlDbType.NVarChar, 10)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(mmrParam);

                    cmd.ExecuteNonQuery();
                    model.MMRNumber = mmrParam.Value?.ToString() ?? string.Empty;
                }
            }

            return Json(new { success = true, message = "Patient added successfully", mmr = model.MMRNumber });
        }

        // Edit Patient
        [HttpPost]
        public IActionResult EditPatient([FromBody] Patient model)
        {
            if (!ModelState.IsValid) return BadRequest("Invalid data");

            int? memId = null;
            if (!string.IsNullOrWhiteSpace(model.Membership))
                memId = GetMembershipIdByName(model.Membership);

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EditPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", model.PatientId);
                    cmd.Parameters.AddWithValue("@FullName", model.FullName);
                    cmd.Parameters.AddWithValue("@Gender", model.Gender);
                    cmd.Parameters.AddWithValue("@Phone", model.Phone ?? "");
                    cmd.Parameters.AddWithValue("@Address", model.Address ?? "");
                    cmd.Parameters.AddWithValue("@MembershipId", memId.HasValue ? (object)memId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@DOB", model.DOB.HasValue ? (object)model.DOB.Value : DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }

            return Json(new { success = true, message = "Patient updated successfully" });
        }

        // Delete Patient
        [HttpPost]
        public IActionResult DeletePatient(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_DeletePatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return Json(new { success = true, message = "Patient deleted successfully" });
        }

        // ------------------- Helpers -------------------

        private List<Patient> GetAllPatients()
        {
            var patients = new List<Patient>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT p.*, m.MembershipType FROM TblPatient p LEFT JOIN TblMembership m ON p.MembershipId = m.MembershipId WHERE p.IsActive = 1", con))
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        patients.Add(new Patient
                        {
                            PatientId = Convert.ToInt32(rdr["PatientId"]),
                            MMRNumber = rdr["MMRNumber"].ToString(),
                            FullName = rdr["FullName"].ToString(),
                            Gender = rdr["Gender"].ToString(),
                            Phone = rdr["Phone"].ToString(),
                            Address = rdr["Address"] != DBNull.Value ? rdr["Address"].ToString() : null,
                            Membership = rdr["MembershipType"] != DBNull.Value ? rdr["MembershipType"].ToString() : null,
                            DOB = rdr["DOB"] != DBNull.Value ? Convert.ToDateTime(rdr["DOB"]) : (DateTime?)null,
                            IsActive = Convert.ToBoolean(rdr["IsActive"])
                        });
                    }
                }
            }
            return patients;
        }

        private List<Patient> SearchPatients(string keyword)
        {
            var patients = new List<Patient>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_SearchPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Keyword", keyword);
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            patients.Add(new Patient
                            {
                                PatientId = Convert.ToInt32(rdr["PatientId"]),
                                MMRNumber = rdr["MMRNumber"].ToString(),
                                FullName = rdr["FullName"].ToString(),
                                Gender = rdr["Gender"].ToString(),
                                Phone = rdr["Phone"].ToString(),
                                Address = rdr["Address"] != DBNull.Value ? rdr["Address"].ToString() : null,
                                Membership = rdr["MembershipId"] != DBNull.Value ? rdr["MembershipId"].ToString() : null,
                                DOB = rdr["DOB"] != DBNull.Value ? Convert.ToDateTime(rdr["DOB"]) : (DateTime?)null,
                                IsActive = Convert.ToBoolean(rdr["IsActive"])
                            });
                        }
                    }
                }
            }
            return patients;
        }

        private int? GetMembershipIdByName(string membershipName)
        {
            if (string.IsNullOrWhiteSpace(membershipName)) return null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MembershipId FROM TblMembership WHERE MembershipType = @Type", con))
                {
                    cmd.Parameters.AddWithValue("@Type", membershipName);
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : (int?)null;
                }
            }
        }
    }
}
