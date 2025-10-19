using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        IEnumerable<Patient> GetAllPatients(string? search = null);
        Patient? GetPatientById(int id);
        void AddPatient(Patient patient);
        void UpdatePatient(Patient patient);
        void DeletePatient(int id);
    }
}

