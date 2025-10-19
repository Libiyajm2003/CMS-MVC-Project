using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IReceptionistService
    {
        IEnumerable<Patient> SearchPatients(string keyword);
        IEnumerable<Appointment> GetAppointmentsForReceptionist(int userId);
    }
}




