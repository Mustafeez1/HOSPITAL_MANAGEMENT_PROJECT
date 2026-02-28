using System;

namespace HospitalManagement.Domain.Core.Exceptions;

public class DatabaseConnectionException : Exception
{
    public DatabaseConnectionException(){}
    public DatabaseConnectionException(string msg) : base(msg){}
}
