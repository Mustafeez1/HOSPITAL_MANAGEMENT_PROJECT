using System;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Domain.Core.Exceptions;
using HospitalManagement.Domain.Core.Interfaces;
using HospitalManagement.Infrastructure.Repositories;

namespace HospitalManagement.Application.Services;

public class DoctorService: IDoctorService
{
    private readonly IRepository<Doctor> repository;
    public DoctorService(IRepository<Doctor> repository3)
    {
        repository = repository3;
    }
    public void AddDoctor(Doctor doctor)
    {
        if (string.IsNullOrEmpty(doctor.Name))
        {
            throw new InvalidDoctorException("Doctor name cannot be empty.");
        }
        if(doctor.ConsultantFee <= 0)
        {
            throw new InvalidDoctorException("Consultation Fee should be greater than zero.");
        }
        if (string.IsNullOrEmpty(doctor.Specialization))
        {
            throw new InvalidDoctorException("Specialization cannot be empty.");
        }
        repository.Add(doctor);
    }
    public List<Doctor> GetDoctors()
    {
        DoctorRepositoryMemory doctorRepositoryMemory = new DoctorRepositoryMemory();
        var doctors = doctorRepositoryMemory.GetAll();
        if(doctors.Count == 0)
        {
            throw new InvalidDoctorException("list is empty");
        }
        return doctors;
    }
}
