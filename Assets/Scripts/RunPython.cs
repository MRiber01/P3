using System;
using System.Collections;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UnityEngine;
using Debug = UnityEngine.Debug;

public static class RunPython
{
    public static bool stopOnExit = true;
    
    private static bool shuttingDown;
    private static Process process = new Process();
    
    public static string python;
    public static string pathToPython;

    public static void LaunchPythonScript()
    {
        string pythonMainFile = "Pythons Scripts/Main.py";
        string pathToFile = Path.GetFullPath(pythonMainFile);
        
        PythonScript script = new PythonScript("Main.py", pathToFile, "", true);
        Launch(script);
    }

    private static void Launch(PythonScript script)
    {
        Debug.Log(script.name + " " + script.arguments + " " + script.path);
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
        
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            python = ".venv/bin/python";
            pathToPython = Path.GetFullPath(python);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            python = ".venv/Scripts/python.exe";
            pathToPython = Path.GetFullPath(python);
        }
        
        try
        {
            var info = new ProcessStartInfo
            {
                FileName = pathToPython,
                Arguments = $"\"{path}\" {script.arguments}",
                WorkingDirectory = Path.GetDirectoryName(path),
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = false,
                RedirectStandardError = false
            };
            process = Process.Start(info);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError($"Failed to start {script.name}: {e.Message}");
        }
    }
    
    public static void StopProcesses()
    {
        process.Kill();
        
        if (shuttingDown)
            return;

        shuttingDown = true;

        if (!stopOnExit)
            return;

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

    public static void KillProcess()
    {
        process.Kill();
    }
}