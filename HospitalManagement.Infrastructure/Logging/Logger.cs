using System;
using System.IO;
using System.Diagnostics.CodeAnalysis;

namespace HospitalManagement.Infrastructure.Logging;

public class Logger
{
    private static readonly string filepath = "errorlog.txt";
    public static void Log(Exception ex)
    {
        using (StreamWriter writer = new StreamWriter(filepath, true))
        {
            writer.WriteLine(" Date " + DateTime.Now);
            writer.WriteLine(" Messgae " + ex.Message);
            writer.WriteLine(" Stack Trace " + ex.StackTrace);
            writer.WriteLine("--------------------------------------------------");
        }
    }
}
