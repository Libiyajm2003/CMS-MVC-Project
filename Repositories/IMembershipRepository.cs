using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        IEnumerable<Membership> GetAllMemberships();
        Membership? GetMembershipById(int id);
        void AddMembership(Membership membership);
        void UpdateMembership(Membership membership);
        void DeleteMembership(int id);
    }
}
