using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace ClinicManagementSystem.Repositories.Implementations
{
    public class PatientRepositoryImpl : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        public IEnumerable<Patient> GetAllPatients(string? search = null)
        {
            var patients = new List<Patient>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand(
                    search != null ? "sp_SearchPatient" : "SELECT p.*, m.MembershipType FROM TblPatient p LEFT JOIN TblMembership m ON p.MembershipId = m.MembershipId WHERE p.IsActive = 1", con))
                {
                    cmd.CommandType = search != null ? CommandType.StoredProcedure : CommandType.Text;
                    if (search != null)
                        cmd.Parameters.AddWithValue("@Keyword", search);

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
                                Membership = rdr["MembershipType"] != DBNull.Value ? rdr["MembershipType"].ToString() : null,
                                DOB = rdr["DOB"] != DBNull.Value ? Convert.ToDateTime(rdr["DOB"]) : null,
                                IsActive = Convert.ToBoolean(rdr["IsActive"])
                            });
                        }
                    }
                }
            }
            return patients;
        }

        public Patient? GetPatientById(int id)
        {
            return GetAllPatients().FirstOrDefault(p => p.PatientId == id);
        }

        public void AddPatient(Patient patient)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                    cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                    cmd.Parameters.AddWithValue("@Phone", patient.Phone);
                    cmd.Parameters.AddWithValue("@Address", patient.Address ?? "");
                    cmd.Parameters.AddWithValue("@MembershipId", patient.Membership != null ? GetMembershipId(patient.Membership) : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DOB", patient.DOB.HasValue ? patient.DOB.Value : (object)DBNull.Value);

                    SqlParameter mmrParam = new SqlParameter("@MMRNumber", SqlDbType.NVarChar, 10) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(mmrParam);

                    cmd.ExecuteNonQuery();
                    patient.MMRNumber = mmrParam.Value.ToString();
                }
            }
        }

        public void UpdatePatient(Patient patient)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EditPatient", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PatientId", patient.PatientId);
                    cmd.Parameters.AddWithValue("@FullName", patient.FullName);
                    cmd.Parameters.AddWithValue("@Gender", patient.Gender);
                    cmd.Parameters.AddWithValue("@Phone", patient.Phone);
                    cmd.Parameters.AddWithValue("@Address", patient.Address ?? "");
                    cmd.Parameters.AddWithValue("@MembershipId", patient.Membership != null ? GetMembershipId(patient.Membership) : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@DOB", patient.DOB.HasValue ? patient.DOB.Value : (object)DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeletePatient(int id)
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
        }

        // Helper to get MembershipId from Membership name
        private int? GetMembershipId(string membershipName)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT MembershipId FROM TblMembership WHERE MembershipType = @Type", con))
                {
                    cmd.Parameters.AddWithValue("@Type", membershipName);
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : null;
                }
            }
        }
    }
}

