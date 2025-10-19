using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IReceptionistRepository
    {
        IEnumerable<Patient> SearchPatients(string keyword);
        IEnumerable<Appointment> GetAppointmentsForReceptionist(int userId);
        // Add any other receptionist-specific queries
    }
}
