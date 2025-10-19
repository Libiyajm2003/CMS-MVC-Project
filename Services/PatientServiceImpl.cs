using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services.Implementations
{
    public class PatientServiceImpl : IPatientService
    {
        private readonly IPatientRepository _patientRepository;

        public PatientServiceImpl(IPatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }

        public IEnumerable<Patient> GetPatients(string? search = null) => _patientRepository.GetAllPatients(search);

        public Patient? GetPatientById(int id) => _patientRepository.GetPatientById(id);

        public void AddPatient(Patient patient) => _patientRepository.AddPatient(patient);

        public void UpdatePatient(Patient patient) => _patientRepository.UpdatePatient(patient);

        public void DeletePatient(int id) => _patientRepository.DeletePatient(id);
    }
}
