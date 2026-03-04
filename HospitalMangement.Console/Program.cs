using System;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Domain.Core.Exceptions;
using HospitalManagement.Infrastructure.Logging;
using HospitalManagement.Infrastructure.Repositories;
using HospitalManagement.Application.Services;
class Program
{
    public static void Main(string[] args)
    {
        var doctorRepository = new DoctorRepositoryMemory();
        var patientRepository = new PatientRepositoryMemory();

        var doctorService = new DoctorService(doctorRepository);
        var patientService = new PatientService(patientRepository, doctorRepository);

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine();
            Console.WriteLine("----- Hospital Management System -----");
            Console.WriteLine("1. Add Doctor");
            Console.WriteLine("2. List Doctors");
            Console.WriteLine("3. Add Patient");
            Console.WriteLine("4. List Patients");
            Console.WriteLine("5. Find Patient by Name");
            Console.WriteLine("6. Edit Patient");
            Console.WriteLine("7. Delete Patient");
            Console.WriteLine("8. Exit");
            Console.Write("Select an option: ");

            try
            {
                string input = Console.ReadLine() ?? string.Empty;
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Please enter a valid numeric choice.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddDoctor(doctorService, doctorRepository);
                        break;
                    case 2:
                        ListDoctors(doctorService);
                        break;
                    case 3:
                        AddPatient(patientService, doctorRepository);
                        break;
                    case 4:
                        ListPatients(patientService);
                        break;
                    case 5:
                        FindPatient(patientService);
                        break;
                    case 6:
                        EditPatient(patientService);
                        break;
                    case 7:
                        DeletePatient(patientService);
                        break;
                    case 8:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
    private static void AddDoctor(DoctorService doctorService, DoctorRepositoryMemory doctorRepository){
        try{
            Console.WriteLine("Enter doctor id: ");
            if(!int.TryParse(Console.ReadLine(), out int id)){
                Console.WriteLine("Invalid id");
                return;
            }
            Console.WriteLine("Enter Dcotor name");
            var name = Console.ReadLine();
            Console.WriteLine("Enter Specilization: ");
            var specialization = Console.ReadLine();
            Console.WriteLine("Eter Consultant Fee");
            if(!decimal.TryParse(Console.ReadLine(), out decimal fee)){
                Console.WriteLine("Invalid fee");
                return;
            }
            Doctor doctor = new Doctor(id, name, specialization, fee);
            doctorService.AddDoctor(doctor);
            Console.WriteLine("Doctor added successfully.");
        }
        catch(InvalidDoctorException ex) {
            Console.WriteLine($"invalid doctor : {ex.Message}");
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Failed to add doctor: {ex.Message}");
        }
    }
    private static void ListDoctors(DoctorService doctorService){
        try{
            var doctor = doctorService.GetDoctors();
            Console.WriteLine("--- Doctors ---");
            foreach (var item in doctor)
            {
                Console.WriteLine($"Id : {item.DoctorId}, Name: {item.Name}, Specialization: {item.Specialization}, Fee:{item.ConsultantFee}");
            }
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Could not list doctors: {ex.Message}");
        }
    }
    private static void AddPatient(PatientService patientService, DoctorRepositoryMemory doctorRepositoryMemory){
        try{
            Console.WriteLine("enter Patient id: ");
            if(!int.TryParse(Console.ReadLine(), out int id)){
                Console.WriteLine("Inalid Patient id");
                return;
            }
            Console.WriteLine("Enter patient name: ");
            var name = Console.ReadLine();
            Console.WriteLine("Enter age");
            if(!int.TryParse(Console.ReadLine(), out int age)){
                Console.WriteLine("Invalid age");
                return;
            }
            Console.WriteLine("Enter Condition: ");
            var condition = Console.ReadLine();
            Console.WriteLine("Enter Appointment date: ");
            if(!DateTime.TryParse(Console.ReadLine(), out DateTime appt)){
                Console.WriteLine("Invalid date.");
                return;
            }
            Console.WriteLine("Enter assigned doctor id");
            if(!int.TryParse(Console.ReadLine(), out int docId)){
                Console.WriteLine("Invalid doctor id");
                return;
            }
            var doc = doctorRepositoryMemory.GetById(docId);
            if(doc == null){
                Console.WriteLine("Assigned doctor doesnot exist");
                return;
            }
            var patient = new Patient{
                PatientId = id,
                Name = name,
                Age = age,
                Condition = condition,
                AppointmentDate = appt,
                DoctorId = docId
            };
            patientService.AddPatient(patient);
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Failed to add Patient: {ex.Message}");
        }
    }

    private static void ListPatients(PatientService patientService){
        try{
            var patients = patientService.GetAllPatients();
            Console.WriteLine("--- Patients ---");
            foreach (var item in patients)
            {
                Console.WriteLine($"Id: {item.PatientId}, Name: {item.Name}, Age: {item.Age}, Condition: {item.Condition}, Appointment: {item.AppointmentDate}, DoctorId: {item.DoctorId}");
            }

        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Could not list patients: {ex.Message}");

        }

    }
    private static void FindPatient(PatientService patientService){
        try{
            Console.WriteLine("Enter Patient name to search: ");
            var name = Console.ReadLine();
            var patient = patientService.FindPatientByName(name);
            Console.WriteLine($"Found Id: {patient.PatientId}, Name: {patient.Name}, Age: {patient.Age}, Condition: {patient.Condition}");
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Search failed: {ex.Message}");
        }
    }
    private static void EditPatient(PatientService patientService){
        try{
            Console.WriteLine("Enter Pateint id to edit");
            if(!int.TryParse(Console.ReadLine(), out int id)){
                Console.WriteLine("Invalid id");
                return;

            }
            Console.WriteLine("Enter new name");
            var name = Console.ReadLine();
            Console.WriteLine("Enter new age");
            if(!int.TryParse(Console.ReadLine(), out int age)){
                Console.WriteLine("Invalid age");
                return;
            }
            Console.WriteLine("Enter new condition: ");
            var condition = Console.ReadLine();
            var patient = new Patient{
                PatientId = id,
                Name = name,
                Age =age,
                Condition = condition,
                AppointmentDate = DateTime.Now
            };
            patientService.EditPatient(patient);
            Console.WriteLine("Patient Updated");
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Edit Failed: {ex.Message}");
        }
    }
    private static void DeletePatient(PatientService patientService){
        try{
            Console.WriteLine("Enter Patient Id to delete");
            if(!int.TryParse(Console.ReadLine(), out int id)){
                Console.WriteLine("Invalid id");
                return;
            }
            patientService.DeletePatient(id);
            Console.WriteLine("Patient Deleted");
        }
        catch(Exception ex){
            Logger.Log(ex);
            Console.WriteLine($"Delete Failed: {ex.Message}");
        }
    }

    
}