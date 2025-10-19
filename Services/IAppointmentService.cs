using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IAppointmentService
    {
        IEnumerable<Appointment> GetAppointments();
        Appointment? GetAppointmentById(int id);
        void AddAppointment(Appointment appointment);
        void UpdateAppointment(Appointment appointment);
        void DeleteAppointment(int id);
    }
}
