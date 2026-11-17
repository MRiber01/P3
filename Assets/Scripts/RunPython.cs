using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class RunPython : MonoBehaviour
{
    [Serializable]
    public class PythonScript
    {
        public string name;
        public string path;
        public string arguments;
        public bool launchOnStart = true;
    }

    public string pythonExecutable = "python";
    public List<PythonScript> scripts = new List<PythonScript>();
    public float startupDelay = 1f;
    public bool stopOnExit = true;

    private readonly List<Process> processes = new List<Process>();
    private bool shuttingDown;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(startupDelay);

        foreach (var script in scripts)
        {
            if (script.launchOnStart)
                Launch(script);
        }
    }

    private void Launch(PythonScript script)
    {
        if (string.IsNullOrWhiteSpace(script.path))
            return;

        string path = Path.IsPathRooted(script.path)
            ? script.path
            : Path.GetFullPath(Path.Combine(Application.dataPath, "..", script.path));

        if (!File.Exists(path))
        {
            UnityEngine.Debug.LogError($"Python script not found: {path}");
            return;
        }

        try
        {
            var info = new ProcessStartInfo
            {
                FileName = pythonExecutable,
                Arguments = $"\"{path}\" {script.arguments}",
                WorkingDirectory = Path.GetDirectoryName(path),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = false,
                RedirectStandardError = false
            };

            var process = Process.Start(info);

            if (process != null)
                processes.Add(process);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"Failed to start {script.name}: {e.Message}");
        }
    }

    private void StopProcesses()
    {
        if (shuttingDown)
            return;

        shuttingDown = true;

        if (!stopOnExit)
            return;

        foreach (var process in processes)
        {
            try
            {
                if (!process.HasExited)
                    process.Kill();
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning(e.Message);
            }
            finally
            {
                process.Dispose();
            }
        }

        processes.Clear();
    }

    private void OnApplicationQuit()
    {
        StopProcesses();
    }

    private void OnDestroy()
    {
        StopProcesses();
    }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    /*
    public static void checkComputer()
    {
        string pythonMainFile = "Main.py";
        string pathToFile = Path.GetFullPath(pythonMainFile);

        try
        {
            ProcessStartInfo PSI = new ProcessStartInfo();
            {
                PSI.FileName = "Python.app";
                PSI.Arguments = pathToFile;
                PSI.UseShellExecute = false;
                PSI.RedirectStandardOutput = true;
                PSI.RedirectStandardError = true;
                PSI.CreateNoWindow = true;
            }

            using (Process process = Process.Start(PSI))
            {
                Debug.Log("Process started");

                using (StreamReader reader = process.StandardOutput)
                {
                    string stderr = process.StandardError.ReadToEnd(); // Here are the exceptions from our Python script
                    Debug.Log(stderr);
                    string result = reader.ReadToEnd(); // Here is the result of StdOut(for example: print "test")
                    Debug.Log(result);
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    } */
    
    /*
    public static void RemoveFileSecurity(string fileName, string account, FileSystemRights rights, AccessControlType controlType))
    {
        FileSecurity fileSecurity = new FileSecurity();
        FileInfo fileInfo = new(fileName);
        FileSecurity fSecurity = fileInfo.GetAccessControl();

        // Remove the FileSystemAccessRule from the security settings.
        fSecurity.RemoveAccessRule(new FileSystemAccessRule(account, rights, controlType));

        // Set the new access settings.
        fileInfo.SetAccessControl(fSecurity);
    }
        
    void PassSecurity()
    {
        const FileSystemRights C_FsrGenericExecute = FileSystemRights.ExecuteFile;
            
        try 
        {
            string fileName = "test.xml";
                
            Console.WriteLine($"Removing access control entry from {fileName}");
            // Remove the access control entry from the file.
            RemoveFileSecurity(fileName, fileName, @"DomainName\AccountName",
                FileSystemRights.ExecuteFile, AccessControlType.Allow );
            Console.WriteLine("Done.");
        }
        catch (Exception e) 
        {
            Console.WriteLine(e); 
        }
    } */
        
        /*
        string pythonMainFile = "Pythons Scripts/Main.py";
        string pathToFile;
        
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            // Your mac code here.
            pathToFile = Path.GetFullPath(pythonMainFile);

            try
            {
                ProcessStartInfo PSI = new ProcessStartInfo();
                PSI.FileName = pathToFile;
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

            try
            {
                ProcessStartInfo PSI = new ProcessStartInfo();
                PSI.FileName = pathToFile;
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
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            // linux code here
            Debug.Log("Linux: ");
        }
    */
    public string findFilePath(string path, string file)
    {
        string fileDir = "not this";
        if (path.EndsWith(file)) 
            fileDir = path;
        return fileDir;
    }
}