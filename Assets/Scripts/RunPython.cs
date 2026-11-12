using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class RunPython
{
    public static void checkComputer()
    {
        string currDirectory = "Scripts/";
        string pathToDirectory;
        
        string pythonMainFile = "Pythons Scripts/Main.py";
        string pathToFile;
        
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            // Your mac code here.
            pathToDirectory = Path.GetFullPath(currDirectory);
            pathToFile = Path.GetFullPath(pythonMainFile);

            try
            {
                ProcessStartInfo PSI = new ProcessStartInfo();
                PSI.FileName = pathToFile;
                PSI.WorkingDirectory = pathToDirectory;
                PSI.UseShellExecute = false;
                PSI.RedirectStandardOutput = true;
                PSI.RedirectStandardError = true;
                PSI.CreateNoWindow = true;
                
                Process.Start(PSI);
                Debug.Log("Process started");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            
            Debug.Log("Mac: " + pathToFile);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            pathToFile = Path.GetFullPath(pythonMainFile);
            Debug.Log("Windows: " + pathToFile);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            // linux code here
            Debug.Log("Linux: ");
        }
    }
    
    public string findFilePath(string path, string file)
    {
        string fileDir = "not this";
        if (path.EndsWith(file))
            fileDir = path;
        return fileDir;
    }
}