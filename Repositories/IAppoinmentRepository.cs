using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories
{
    public interface IAppointmentRepository
    {
        int AddAppointment(Appointment appointment);
        IEnumerable<Appointment> GetAppointmentsByPatientMMR(string mmr);
        IEnumerable<Appointment> GetAllAppointments();
    }
}
