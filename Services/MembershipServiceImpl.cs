using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using System.Collections.Generic;
using System.Linq;

namespace ClinicManagementSystem.Services
{
    public class MembershipServiceImpl : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;

        public MembershipServiceImpl(IMembershipRepository membershipRepository)
        {
            _membershipRepository = membershipRepository;
        }

        public List<Membership> GetAllMemberships()
        {
            return _membershipRepository.GetAllMemberships();
        }

        public Membership? GetMembershipById(int? membershipId)
        {
            if (!membershipId.HasValue) return null;
            return _membershipRepository.GetAllMemberships()
                                        .FirstOrDefault(m => m.MembershipId == membershipId.Value);
        }
    }
}
