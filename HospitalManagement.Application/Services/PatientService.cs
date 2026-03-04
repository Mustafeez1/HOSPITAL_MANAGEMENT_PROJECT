using System;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Domain.Core.Exceptions;
using HospitalManagement.Domain.Core.Interfaces;
using HospitalManagement.Infrastructure.Repositories;

namespace HospitalManagement.Application.Services;

public class PatientService : IPatientService
{
    
    private readonly IRepository<Patient> _patientRepos;
    private readonly IRepository<Doctor> _doctorRepos;
    public PatientService(IRepository<Patient> repository, IRepository<Doctor> repository1)
    {
        _patientRepos = repository;
        _doctorRepos = repository1;
    }
    public void AddPatient(Patient patient)
    {
        if(patient.Age < 0)
        {
            throw new InvalidDoctorException("Age must ne greater than 0.");
        }
        var doctor = _doctorRepos.GetById(patient.DoctorId);
        if(doctor == null)
        {
            throw new InvalidDoctorException("Assigned doctor does not exist.");
        }
        if(patient.AppointmentDate < DateTime.Now)
        {
            throw new Exception("Appointment date cannot be in the past.");
        }
        _patientRepos.Add(patient);
    }
    public List<Patient> GetAllPatients()
    {
        PatientRepositoryMemory patientRepositoryMemory = new PatientRepositoryMemory();
        var patient = patientRepositoryMemory.GetAll();
        if(patient.Count == 0)
        {
            throw new Exception("Patient list is empty.");
        }
        return patient;
    }
    public Patient FindPatientByName(string name)
    {
        var patient = _patientRepos.GetAll().FirstOrDefault(p => p.Name== name);
        if(patient == null)
        {
            throw new PatientNotFoundException("Patient not found");
        }
        return patient;
    }
    public void EditPatient(Patient patient)
    {
        var editing_patient = _patientRepos.GetById(patient.PatientId);
        if(editing_patient == null)
        {
            throw new PatientNotFoundException("Patient not found.");
        }
        _patientRepos.Update(patient);
    }
    public void DeletePatient(int id)
    {
        var patient = _patientRepos.GetById(id);
        if(patient == null)
        {
            throw new PatientNotFoundException("Patient not found");
        }
        _patientRepos.Delete(id);
    }
}
