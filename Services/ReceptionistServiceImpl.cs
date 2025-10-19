using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Implementations
{
    public class ReceptionistServiceImpl : IReceptionistService
    {
        private readonly IReceptionistRepository _receptionistRepository;

        public ReceptionistServiceImpl(IReceptionistRepository receptionistRepository)
        {
            _receptionistRepository = receptionistRepository;
        }

        public IEnumerable<Patient> SearchPatients(string keyword) => _receptionistRepository.SearchPatients(keyword);

        public IEnumerable<Appointment> GetAppointmentsForReceptionist(int userId) => _receptionistRepository.GetAppointmentsForReceptionist(userId);
    }
}
