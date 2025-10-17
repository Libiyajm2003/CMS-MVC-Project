using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories
{
    public interface IPatientRepository
    {
        string AddPatient(Patient patient);
        void EditPatient(Patient patient);
        void DeletePatient(int patientId);
        Patient? GetPatientById(int patientId);
        IEnumerable<Patient> GetAllPatients();
    }
}
