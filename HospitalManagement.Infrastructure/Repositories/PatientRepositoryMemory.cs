using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Domain.Core.Interfaces;

namespace HospitalManagement.Infrastructure.Repositories
{
    public class PatientRepositoryMemory : IRepository<Patient>
    {
        private static List<Patient> _patients = new List<Patient>();
        public void Add(Patient patient)
        {
            _patients.Add(patient);
            Console.WriteLine("Patients added");

        }
        public List<Patient> GetAll()
        {
            return _patients;
        }
        public Patient GetById(int id)
        {
            return _patients.FirstOrDefault(k => k.PatientId == id)!;
        }
        public void Update(Patient patient)
        {
            var result = GetById(patient.PatientId);
            if (result != null)
            {
                result.Name = patient.Name;
                result.Age = patient.Age;
                result.Condition = patient.Condition;
                result.AppointmentDate = patient.AppointmentDate;
            }

        }
        public void Delete(int id)
        {
            var result = GetById(id);
            if (result != null)
            {
                _patients.Remove(result);
            }
        }
    }
}