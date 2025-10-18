using ClinicManagementSystem.Models;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories
{
    public class PatientRepositoryImpl : IPatientRepository
    {
        private readonly string _connectionString;

        public PatientRepositoryImpl(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MVCConnectionString");
        }

        public string AddPatient(Patient patient)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();

            // Generate MMR
            int nextId = 1;
            SqlCommand maxIdCmd = new("SELECT ISNULL(MAX(PatientId),0)+1 FROM TblPatient", con);
            nextId = (int)maxIdCmd.ExecuteScalar();
            string mmr = "MMR" + nextId.ToString("D4"); // MMR0001

            SqlCommand cmd = new(
                @"INSERT INTO TblPatient (MMRNumber, FullName, Gender, Age, Phone, Address, MembershipId, DOB, IsActive)
                  VALUES (@MMR, @FullName, @Gender, @Age, @Phone, @Address, @MembershipId, @DOB, 1)", con);

            cmd.Parameters.AddWithValue("@MMR", mmr);
            cmd.Parameters.AddWithValue("@FullName", patient.FullName);
            cmd.Parameters.AddWithValue("@Gender", patient.Gender);
            cmd.Parameters.AddWithValue("@Age", patient.Age);
            cmd.Parameters.AddWithValue("@Phone", patient.Phone);
            cmd.Parameters.AddWithValue("@Address", (object?)patient.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MembershipId", (object?)patient.MembershipId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOB", (object?)patient.DOB ?? DBNull.Value);

            cmd.ExecuteNonQuery();

            return mmr;
        }
        public void EditPatient(Patient patient)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();
            SqlCommand cmd = new(
                @"UPDATE TblPatient SET FullName=@FullName, Gender=@Gender, Age=@Age,
          Phone=@Phone, Address=@Address, MembershipId=@MembershipId, DOB=@DOB,
          IsActive=@IsActive
          WHERE PatientId=@PatientId", con);

            cmd.Parameters.AddWithValue("@PatientId", patient.PatientId);
            cmd.Parameters.AddWithValue("@FullName", patient.FullName);
            cmd.Parameters.AddWithValue("@Gender", patient.Gender);
            cmd.Parameters.AddWithValue("@Age", patient.Age);
            cmd.Parameters.AddWithValue("@Phone", patient.Phone);
            cmd.Parameters.AddWithValue("@Address", (object?)patient.Address ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MembershipId", (object?)patient.MembershipId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOB", (object?)patient.DOB ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsActive", patient.IsActive); // ✅ Add this line

            cmd.ExecuteNonQuery();
        }

        public void DeletePatient(int patientId)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();
            SqlCommand cmd = new("UPDATE TblPatient SET IsActive=0 WHERE PatientId=@PatientId", con);
            cmd.Parameters.AddWithValue("@PatientId", patientId);
            cmd.ExecuteNonQuery();
        }

        public Patient? GetPatientById(int patientId)
        {
            using SqlConnection con = new(_connectionString);
            con.Open();
            SqlCommand cmd = new("SELECT * FROM TblPatient WHERE PatientId=@Id", con);
            cmd.Parameters.AddWithValue("@Id", patientId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Patient
                {
                    PatientId = (int)reader["PatientId"],
                    MMRNumber = reader["MMRNumber"].ToString()!,
                    FullName = reader["FullName"].ToString()!,
                    Gender = reader["Gender"].ToString()!,
                    Age = (int)reader["Age"],
                    Phone = reader["Phone"].ToString()!,
                    Address = reader["Address"].ToString(),
                    MembershipId = reader["MembershipId"] == DBNull.Value ? null : (int?)reader["MembershipId"],
                    DOB = reader["DOB"] == DBNull.Value ? null : (DateTime?)reader["DOB"],
                    IsActive = (bool)reader["IsActive"]
                };
            }
            return null;
        }

        public IEnumerable<Patient> GetAllPatients()
        {
            List<Patient> list = new();
            using SqlConnection con = new(_connectionString);
            con.Open();
            SqlCommand cmd = new("SELECT * FROM TblPatient WHERE IsActive=1", con);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Patient
                {
                    PatientId = (int)reader["PatientId"],
                    MMRNumber = reader["MMRNumber"].ToString()!,
                    FullName = reader["FullName"].ToString()!,
                    Gender = reader["Gender"].ToString()!,
                    Age = (int)reader["Age"],
                    Phone = reader["Phone"].ToString()!,
                    Address = reader["Address"].ToString(),
                    MembershipId = reader["MembershipId"] == DBNull.Value ? null : (int?)reader["MembershipId"],
                    DOB = reader["DOB"] == DBNull.Value ? null : (DateTime?)reader["DOB"],
                    IsActive = (bool)reader["IsActive"]
                });
            }
            return list;
        }
    }
}
