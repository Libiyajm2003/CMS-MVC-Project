using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using System;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public class AppointmentServiceImpl : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepo;

        public AppointmentServiceImpl(IAppointmentRepository appointmentRepo)
        {
            _appointmentRepo = appointmentRepo;
        }

        public int BookAppointment(Appointment appointment)
        {
            if (appointment.AppointmentDate.Date != DateTime.Today && appointment.AppointmentDate.Date != DateTime.Today.AddDays(1))
                throw new Exception("Appointment can only be booked for today or tomorrow.");

            int token = _appointmentRepo.AddAppointment(appointment);
            return token;
        }

        public IEnumerable<Appointment> GetAppointmentsByPatientMMR(string mmr)
        {
            return _appointmentRepo.GetAppointmentsByPatientMMR(mmr);
        }

        public IEnumerable<Appointment> GetAllAppointments()
        {
            return _appointmentRepo.GetAllAppointments();
        }
    }
}
