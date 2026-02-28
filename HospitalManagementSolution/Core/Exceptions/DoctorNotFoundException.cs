using System;

namespace HospitalManagement.Domain.Core.Exceptions;

public class DoctorNotFoundException : Exception
{
    public DoctorNotFoundException(){}
    public DoctorNotFoundException(string msg): base(msg) {}
}
