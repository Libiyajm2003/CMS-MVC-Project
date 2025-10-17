using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public interface IPatientService
    {
        string AddPatient(Patient patient);
        void EditPatient(Patient patient);
        void DeletePatient(int patientId);
        Patient? GetPatientById(int patientId);
        IEnumerable<Patient> GetAllPatients();
        void MarkVisited(int patientId); // Optional helper method
    }
}
