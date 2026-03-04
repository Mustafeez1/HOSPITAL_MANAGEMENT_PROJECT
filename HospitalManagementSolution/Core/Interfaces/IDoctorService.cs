using System;
using HospitalManagement.Domain.Core.Entities;

namespace HospitalManagement.Domain.Core.Interfaces;

public interface IDoctorService
{
    void AddDoctor(Doctor doctor);
    List<Doctor> GetDoctors();
}
