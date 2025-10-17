using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories
{
    public interface IMembershipRepository
    {
        List<Membership> GetAllMemberships();
    }
}
