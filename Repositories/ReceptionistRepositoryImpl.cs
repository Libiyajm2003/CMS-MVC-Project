using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using System.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

namespace ClinicManagementSystem.Repositories.Implementations
{
    public class ReceptionistRepositoryImpl : IReceptionistRepository
    {
        private readonly string _connectionString;

        public ReceptionistRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CmsASPDb");
        }

        public IEnumerable<Patient> SearchPatients(string keyword)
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
                                Address = rdr["Address"].ToString(),
                                MembershipId = rdr["MembershipId"] != DBNull.Value ? Convert.ToInt32(rdr["MembershipId"]) : null,
                                DOB = rdr["DOB"] != DBNull.Value ? Convert.ToDateTime(rdr["DOB"]) : null,
                                IsActive = Convert.ToBoolean(rdr["IsActive"])
                            });
                        }
                    }
                }
            }
            return patients;
        }

        public IEnumerable<Appointment> GetAppointmentsForReceptionist(int userId)
        {
            var appointments = new List<Appointment>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TblAppointment WHERE UserId = @UserId AND IsActive = 1", con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            appointments.Add(new Appointment
                            {
                                AppointmentId = Convert.ToInt32(rdr["AppointmentId"]),
                                TokenNo = Convert.ToInt32(rdr["TokenNo"]),
                                AppointmentDate = Convert.ToDateTime(rdr["AppointmentDate"]),
                                TimeSlot = rdr["TimeSlot"].ToString(),
                                ConsultationType = rdr["ConsultationType"].ToString(),
                                PatientMMR = rdr["PatientMMR"].ToString(),
                                DoctorId = Convert.ToInt32(rdr["DoctorId"]),
                                UserId = Convert.ToInt32(rdr["UserId"]),
                                IsVisited = Convert.ToBoolean(rdr["IsVisited"]),
                                IsActive = Convert.ToBoolean(rdr["IsActive"])
                            });
                        }
                    }
                }
            }
            return appointments;
        }
    }
}
