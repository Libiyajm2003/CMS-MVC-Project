using ClinicManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ClinicManagementSystem.Repositories
{
    public class AppointmentRepositoryImpl : IAppointmentRepository
    {
        private readonly List<Appointment> _appointments;

        public AppointmentRepositoryImpl()
        {
            _appointments = new List<Appointment>();
        }

        public int AddAppointment(Appointment appointment)
        {
            appointment.AppointmentId = _appointments.Count + 1;
            appointment.TokenNo = _appointments.Count + 1;
            _appointments.Add(appointment);
            return appointment.TokenNo;
        }

        public IEnumerable<Appointment> GetAppointmentsByPatientMMR(string mmr)
        {
            return _appointments.Where(a => a.PatientMMR == mmr);
        }

        public IEnumerable<Appointment> GetAllAppointments()
        {
            return _appointments;
        }
    }
}
