using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Implementations
{
    public class AppointmentServiceImpl : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentServiceImpl(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public IEnumerable<Appointment> GetAppointments() => _appointmentRepository.GetAllAppointments();

        public Appointment? GetAppointmentById(int id) => _appointmentRepository.GetAppointmentById(id);

        public void AddAppointment(Appointment appointment) => _appointmentRepository.AddAppointment(appointment);

        public void UpdateAppointment(Appointment appointment) => _appointmentRepository.UpdateAppointment(appointment);

        public void DeleteAppointment(int id) => _appointmentRepository.DeleteAppointment(id);
    }
}
