using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public class PatientServiceImpl : IPatientService
    {
        private readonly IPatientRepository _patientRepo;

        public PatientServiceImpl(IPatientRepository patientRepo)
        {
            _patientRepo = patientRepo;
        }

        public string AddPatient(Patient patient)
        {
            // You can add extra validations or business logic here
            return _patientRepo.AddPatient(patient);
        }

        public void EditPatient(Patient patient)
        {
            // Optional: Validate fields before update
            _patientRepo.EditPatient(patient);
        }

        public void DeletePatient(int patientId)
        {
            _patientRepo.DeletePatient(patientId);
        }

        public Patient? GetPatientById(int patientId)
        {
            return _patientRepo.GetPatientById(patientId);
        }

        public IEnumerable<Patient> GetAllPatients()
        {
            return _patientRepo.GetAllPatients();
        }

        public void MarkVisited(int patientId)
        {
            var patient = _patientRepo.GetPatientById(patientId);
            if (patient != null)
            {
                patient.IsVisited = true;
                _patientRepo.EditPatient(patient);
            }
        }
    }
}
