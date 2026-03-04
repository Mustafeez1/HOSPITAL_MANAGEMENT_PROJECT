using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Domain.Core.Interfaces;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class DoctorRepositoryMemory : IRepository<Doctor>
    {
        private static List<Doctor> _doctors = new List<Doctor>();
        public void Add(Doctor doctor)
        {
            if (!_doctors.Contains(doctor))
            {
                _doctors.Add(doctor);
                Console.WriteLine($"Doctor added successfully.");
            }
        }
        public List<Doctor> GetAll()
        {
            return _doctors;
        }
        public Doctor GetById(int id)
        {
            return _doctors.FirstOrDefault(k => k.DoctorId == id)!;
        }
        public void Update(Doctor doctor)
        {
            var result = GetById(doctor.DoctorId);
            if (result != null)
            {
                result.Name = doctor.Name;
                result.Specialization = doctor.Specialization;
                result.ConsultantFee = doctor.ConsultantFee;
            }
        }
        public void Delete(int id)
        {
            var result = GetById(id);
            if (result != null)
            {
                _doctors.Remove(result);
            }
        }
    }
}