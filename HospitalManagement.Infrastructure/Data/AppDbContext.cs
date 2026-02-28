using System;
using HospitalManagement.Domain.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Data;

public class AppDbContext
{
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    string ConnectionString = "Server=locahost;Database=appdb;User Id=sa;Password=Password123@;TrustServerCertificate=True;";
}
