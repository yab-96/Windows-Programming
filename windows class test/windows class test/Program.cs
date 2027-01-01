using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Lab Exam 5: Document Parser & Automated Folder Organizer
Coverage: Chapter 5 (StringWriter, StringReader, DirectoryInfo, FileInfo, File.Copy, File.Move, File.Delete)
Application Type: C# Console Application
Total Marks: 20
Scenario
Develop a Workspace Organizer & Log Formatter Utility that cleans up messy text notes in memory and organizes files across directories on disk.
Tasks
1.Create a multi-line raw string containing at least 4 log entries separated by \n. Use StringWriter (backed by StringBuilder) to add a header and footer to the text in memory, calling Flush() and Close().
2.Read the StringBuilder content using StringReader (while (reader.Peek() > -1)), count each non-empty line, and format them as "Line 1: ...", "Line 2: ...".
3.Use DirectoryInfo to create two directories: D:\Workspace\Incoming and D:\Workspace\Archive (checking .Exists first).
4.Write the formatted lines to D:\Workspace\Incoming\report.txt, inspect its metadata using FileInfo (FullName, DirectoryName, CreationTime, LastAccessTime), then:
oCopy it to report_backup.txt using File.Copy.
oMove the original file to D:\Workspace\Archive\report_final.txt using File.Move.
oAsk the user whether to delete report_backup.txt using File.Delete.
Marking Scheme (20 Marks)
StringWriter (StringBuilder, Flush) and StringReader (Peek, ReadLine) line numbering: 4 Marks
DirectoryInfo creation/checks and FileInfo metadata inspection: 5 Marks
Working File.Copy, File.Move, and conditional File.Delete: 4 Marks
Exception handling (DirectoryNotFoundException, IOException) and clean resource disposal: 4 Marks
Demonstration of actual disk changes and group Q&A: 3 Marks*/
namespace windows_class_test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                string logs = "[info] Application started.\n" +
                              "[warning] Low disk space.\n" +
                              "[warn] Unable to open file.\n" +
                              "[information] Application closed.";

                using (StringWriter writer = new StringWriter(sb))
                {
                    writer.WriteLine("report");
                    writer.WriteLine(logs);
                    writer.WriteLine("end of report");
                    writer.Flush();
                }

                StringBuilder result = new StringBuilder();
                int count = 0;

                using (StringReader reader = new StringReader(sb.ToString()))
                {
                    while (reader.Peek() > -1)
                    {
                        string line = reader.ReadLine();

                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            count++;
                            result.AppendLine("Line " + count + ": " + line);
                        }
                    }
                }

                Console.WriteLine(result);

                DirectoryInfo incoming = new DirectoryInfo(@"D:\Workspace\Incoming");
                DirectoryInfo archive = new DirectoryInfo(@"D:\Workspace\Archive");

                if (!incoming.Exists) incoming.Create();
                if (!archive.Exists) archive.Create();

                string path = @"D:\Workspace\Incoming\report.txt";
                string backup = @"D:\Workspace\Incoming\report_backup.txt";
                string destination = @"D:\Workspace\Archive\report_final.txt";

                File.WriteAllText(path, result.ToString());

                FileInfo file = new FileInfo(path);

                Console.WriteLine(file.FullName);
                Console.WriteLine(file.DirectoryName);
                Console.WriteLine(file.CreationTime);
                Console.WriteLine(file.LastAccessTime);

                File.Copy(path, backup, true);

                if (File.Exists(destination))
                    File.Delete(destination);

                File.Move(path, destination);

                Console.Write("Delete backup? (yes/no): ");

                if (Console.ReadLine().ToLower() == "yes")
                {
                    File.Delete(backup);
                    Console.WriteLine("Backup deleted.");
                }
                else
                {
                    Console.WriteLine("Backup kept.");
                }
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.ReadLine();


        }
    }
}
                
