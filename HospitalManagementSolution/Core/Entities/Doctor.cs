using System;

namespace HospitalManagement.Domain.Core.Entities;

public class Doctor
{
    public int DoctorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }
    public decimal ConsultantFee { get; set; }
    public Doctor(int id, string name, string specialization, decimal fee)
    {
        DoctorId = id;
        Name = name;
        Specialization = specialization;
        ConsultantFee = fee;
    }
    ICollection<Patient> _patients;
    
}
