using System;

namespace HospitalManagement.Domain.Core.Exceptions;

public class PatientNotFoundException : Exception
{
    public PatientNotFoundException() {}
    public PatientNotFoundException(string msg) : base(msg){}
}
