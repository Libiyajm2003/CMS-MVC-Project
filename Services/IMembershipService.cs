using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public interface IMembershipService
    {
        List<Membership> GetAllMemberships();
        Membership? GetMembershipById(int? membershipId);  // Add this method
    }
}
