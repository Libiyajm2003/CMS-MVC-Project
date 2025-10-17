using ClinicManagementSystem.Models;
using ClinicManagementSystem.Repositories;
using ClinicManagementSystem.ViewModels;
using System.Collections.Generic;
using System.Linq;

namespace ClinicManagementSystem.Services
{
    public class ReceptionistServiceImpl : IReceptionistService
    {
        private readonly IPatientRepository _patientRepo;
        private readonly IMembershipRepository _membershipRepo;

        public ReceptionistServiceImpl(IPatientRepository patientRepo, IMembershipRepository membershipRepo)
        {
            _patientRepo = patientRepo;
            _membershipRepo = membershipRepo;
        }

        public string AddPatient(string fullName, string gender, int age, string phone, string? address, int? membershipId, DateTime? dob, out string mmrNumber)
        {
            var patient = new Patient
            {
                FullName = fullName,
                Gender = gender,
                Age = age,
                Phone = phone,
                Address = address,
                MembershipId = membershipId,
                DOB = dob
            };
            mmrNumber = _patientRepo.AddPatient(patient);
            return mmrNumber;
        }

        public void EditPatient(PatientViewModel model)
        {
            var patient = new Patient
            {
                PatientId = model.PatientId,
                FullName = model.FullName,
                Gender = model.Gender,
                Age = model.Age,
                Phone = model.Phone,
                Address = model.Address,
                MembershipId = model.MembershipId,
                DOB = model.DOB,
                MMRNumber = model.MMRNumber
            };
            _patientRepo.EditPatient(patient);
        }

        public void DeletePatient(int patientId)
        {
            _patientRepo.DeletePatient(patientId);
        }

        public PatientViewModel? GetPatientById(int patientId)
        {
            var patient = _patientRepo.GetPatientById(patientId);
            if (patient == null) return null;
            return new PatientViewModel
            {
                PatientId = patient.PatientId,
                FullName = patient.FullName,
                Gender = patient.Gender,
                Age = patient.Age,
                Phone = patient.Phone,
                Address = patient.Address,
                MembershipId = patient.MembershipId,
                DOB = patient.DOB,
                MMRNumber = patient.MMRNumber,
                IsActive = patient.IsActive
            };
        }

        public IEnumerable<PatientViewModel> GetAllPatients()
        {
            return _patientRepo.GetAllPatients().Select(p => new PatientViewModel
            {
                PatientId = p.PatientId,
                FullName = p.FullName,
                Gender = p.Gender,
                Age = p.Age,
                Phone = p.Phone,
                Address = p.Address,
                MembershipId = p.MembershipId,
                DOB = p.DOB,
                MMRNumber = p.MMRNumber,
                IsActive = p.IsActive
            });
        }

        public List<Membership> GetAllMemberships()
        {
            return _membershipRepo.GetAllMemberships();
        }
    }
}
