using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IMembershipService
    {
        IEnumerable<Membership> GetMemberships();
        Membership? GetMembershipById(int id);
        void AddMembership(Membership membership);
        void UpdateMembership(Membership membership);
        void DeleteMembership(int id);
    }
}
