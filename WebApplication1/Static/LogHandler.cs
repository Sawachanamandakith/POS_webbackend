using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using WebApplication1.Interfaces;

namespace biZTrack.Static
{
    public static class LogHandler
    {
        public static void WriteToLog(string exceptionMsg, string methodName)
        {

            DateTime now = new DateTime();

            //var filePath = @"C:\inetpub\wwwroot\backend-Test\BizTrack\ExceptionLogs.txt";
            //var filePath = @"D:\sandaru\billing\MVC template C#\Exceptionlogs\ExceptionLogs.txt";
           // var filePath = @"C: \Users\LENOVO\OneDrive\Desktop\new_pos\billing\billing\MVC template C#\Exceptionlogs";
           var filePath = @"C:\Users\LENOVO\OneDrive\Desktop\new_pos\billing\billing\MVC template C#\Exceptionlogs\ExceptionLogs.txt";

            string message = now.ToString("MM/dd/yyyy HH:mm:ss") + " ~ " + methodName + " ~ " + exceptionMsg + ";";

            using (StreamWriter writer = File.AppendText(filePath))
            {
                writer.WriteLine(message);
            }
        }
    }
}
