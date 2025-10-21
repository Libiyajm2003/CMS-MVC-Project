using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using System.Data.SqlClient;
using System.Data;
using System.Data.SqlClient;

namespace ClinicManagementSystem.Repositories.Implementations
{
    public class MembershipRepositoryImpl : IMembershipRepository
    {
        private readonly string _connectionString;

        public MembershipRepositoryImpl(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MVCConnectionString");
        }

        public IEnumerable<Membership> GetAllMemberships()
        {
            var memberships = new List<Membership>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TblMembership WHERE IsActive = 1", con))
                {
                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            memberships.Add(new Membership
                            {
                                MembershipId = Convert.ToInt32(rdr["MembershipId"]),
                                MembershipType = rdr["MembershipType"].ToString(),
                                MemberDescription = rdr["MemberDescription"].ToString(),
                                InsuredAmount = Convert.ToDecimal(rdr["InsuredAmount"]),
                                IsActive = Convert.ToBoolean(rdr["IsActive"])
                            });
                        }
                    }
                }
            }
            return memberships;
        }

        public Membership? GetMembershipById(int id)
        {
            return GetAllMemberships().FirstOrDefault(m => m.MembershipId == id);
        }

        public void AddMembership(Membership membership)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_AddMembership", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MembershipType", membership.MembershipType);
                    cmd.Parameters.AddWithValue("@MemberDescription", membership.MemberDescription ?? "");
                    cmd.Parameters.AddWithValue("@InsuredAmount", membership.InsuredAmount);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateMembership(Membership membership)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_EditMembership", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MembershipId", membership.MembershipId);
                    cmd.Parameters.AddWithValue("@MembershipType", membership.MembershipType);
                    cmd.Parameters.AddWithValue("@MemberDescription", membership.MemberDescription ?? "");
                    cmd.Parameters.AddWithValue("@InsuredAmount", membership.InsuredAmount);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMembership(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("sp_DeleteMembership", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MembershipId", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
