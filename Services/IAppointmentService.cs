using ClinicManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public interface IAppointmentService
    {
        int BookAppointment(Appointment appointment);
        IEnumerable<Appointment> GetAppointmentsByPatientMMR(string mmr);
        IEnumerable<Appointment> GetAllAppointments();
    }
}
