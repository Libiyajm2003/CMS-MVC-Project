using ClinicManagementSystem.ViewModels;
using ClinicManagementSystem.Models;
using System.Collections.Generic;

namespace ClinicManagementSystem.Services
{
    public interface IReceptionistService
    {
        string AddPatient(string fullName, string gender, int age, string phone, string? address, int? membershipId, DateTime? dob, out string mmrNumber);
        void EditPatient(PatientViewModel model);
        void DeletePatient(int patientId);
        PatientViewModel? GetPatientById(int patientId);
        IEnumerable<PatientViewModel> GetAllPatients();
        List<Membership> GetAllMemberships();
    }
}

