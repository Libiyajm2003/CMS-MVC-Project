using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Implementations
{
    public class MembershipServiceImpl : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;

        public MembershipServiceImpl(IMembershipRepository membershipRepository)
        {
            _membershipRepository = membershipRepository;
        }

        public IEnumerable<Membership> GetMemberships() => _membershipRepository.GetAllMemberships();

        public Membership? GetMembershipById(int id) => _membershipRepository.GetMembershipById(id);

        public void AddMembership(Membership membership) => _membershipRepository.AddMembership(membership);

        public void UpdateMembership(Membership membership) => _membershipRepository.UpdateMembership(membership);

        public void DeleteMembership(int id) => _membershipRepository.DeleteMembership(id);
    }
}
