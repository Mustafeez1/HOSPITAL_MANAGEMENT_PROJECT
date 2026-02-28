using System;

namespace HospitalManagement.Domain.Core.Exceptions;

public class InvalidDoctorException : Exception
{
    public InvalidDoctorException(){}
    public InvalidDoctorException(string msg) : base(msg) {}
}
