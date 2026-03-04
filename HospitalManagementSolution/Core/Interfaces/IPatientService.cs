using System;
using HospitalManagement.Domain.Core.Entities;

namespace HospitalManagement.Domain.Core.Interfaces;

public interface IPatientService
{
    void AddPatient(Patient patient);
    List<Patient> GetAllPatients();
    Patient FindPatientByName(string name);
    void DeletePatient(int id);
}
