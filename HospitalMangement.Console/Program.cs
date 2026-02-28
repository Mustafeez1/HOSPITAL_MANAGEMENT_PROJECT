using System;
using HospitalManagement.Domain.Core.Entities;
using HospitalManagement.Infrastructure.Logging;
class Program
{
    public static void Main(string[] args)
    {
        bool exit = true;
        while (exit)
        {
            Console.WriteLine("----- Hospital Management System -----");
            Console.WriteLine("1. Add Doctor");
            Console.WriteLine("2. Exit");
            Console.Write("Select an option: ");
            try
            {
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        // Console.WriteLine("Enter doctor id: ");
                        // int id = Convert.ToInt32(Console.ReadLine());

                        // Console.WriteLine("Enter doctor Name: ");
                        // string name = Console.ReadLine();

                        // Console.WriteLine("Enter doctor Specilization: ");
                        // string specialization = Console.ReadLine();

                        // Console.WriteLine("Enter Consultant fee: ");
                        // decimal Fee = Convert.ToDecimal(Console.ReadLine());

                        Console.WriteLine("Doctor Added (Dummy - No DB Yet)");
                        break;
                    case 2:
                        exit = false;
                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                Console.WriteLine("Exceptional error");
            }
        }

    }
}