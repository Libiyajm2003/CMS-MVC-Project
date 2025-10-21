using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using System.Data.SqlClient;
using System.Data;

namespace ClinicManagementSystem.Repositories.Implementations
{
    public class AppointmentRepositoryImpl : IAppointmentRepository
    {
        private readonly string _connectionString;

        public AppointmentRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        public IEnumerable<Appointment> GetAllAppointments()
        {
            var appointments = new List<Appointment>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TblAppointment WHERE IsActive = 1", con))
                {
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

        public Appointment? GetAppointmentById(int id)
        {
            return GetAllAppointments().FirstOrDefault(a => a.AppointmentId == id);
        }

        public void AddAppointment(Appointment appointment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddAppointment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientMMR", appointment.PatientMMR);
                    cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                    cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlot", appointment.TimeSlot);
                    cmd.Parameters.AddWithValue("@ConsultationType", appointment.ConsultationType);
                    cmd.Parameters.AddWithValue("@UserId", appointment.UserId);

                    SqlParameter appIdParam = new SqlParameter("@AppointmentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    SqlParameter tokenParam = new SqlParameter("@TokenNo", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(appIdParam);
                    cmd.Parameters.Add(tokenParam);

                    cmd.ExecuteNonQuery();
                    appointment.AppointmentId = (int)appIdParam.Value;
                    appointment.TokenNo = (int)tokenParam.Value;
                }
            }
        }

        public void UpdateAppointment(Appointment appointment)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EditAppointment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AppointmentId", appointment.AppointmentId);
                    cmd.Parameters.AddWithValue("@PatientMMR", appointment.PatientMMR);
                    cmd.Parameters.AddWithValue("@DoctorId", appointment.DoctorId);
                    cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                    cmd.Parameters.AddWithValue("@TimeSlot", appointment.TimeSlot);
                    cmd.Parameters.AddWithValue("@ConsultationType", appointment.ConsultationType);
                    cmd.Parameters.AddWithValue("@UserId", appointment.UserId);
                    cmd.Parameters.AddWithValue("@IsVisited", appointment.IsVisited);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteAppointment(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_DeleteAppointment", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@AppointmentId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
