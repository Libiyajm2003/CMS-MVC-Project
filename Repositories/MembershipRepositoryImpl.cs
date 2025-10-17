using ClinicManagementSystem.Models;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories
{
    public class MembershipRepositoryImpl : IMembershipRepository
    {
        private readonly string _connectionString;

        public MembershipRepositoryImpl(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("MVCConnectionString");
        }

        public List<Membership> GetAllMemberships()
        {
            List<Membership> list = new();
            using SqlConnection con = new(_connectionString);
            con.Open();
            SqlCommand cmd = new("SELECT * FROM TblMembership WHERE IsActive=1", con);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Membership
                {
                    MembershipId = (int)reader["MembershipId"],
                    MembershipType = reader["MembershipType"].ToString()!,
                    MemberDescription = reader["MemberDescription"].ToString(),
                    InsuredAmount = (decimal)reader["InsuredAmount"],
                    IsActive = (bool)reader["IsActive"]
                });
            }
            return list;
        }
    }
}
