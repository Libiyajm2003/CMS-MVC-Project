using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Interfaces
{
    public interface IPatientService
    {
        IEnumerable<Patient> GetPatients(string? search = null);
        Patient? GetPatientById(int id);
        void AddPatient(Patient patient);
        void UpdatePatient(Patient patient);
        void DeletePatient(int id);
    }
}
