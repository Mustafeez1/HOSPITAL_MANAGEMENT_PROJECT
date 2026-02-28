using System;

namespace HospitalManagement.Domain.Core.Interfaces;

public interface IRepository<T>
{
    T Add();
    T GetAll();
    T GetById();
    T Update();
    T Delete();
}
