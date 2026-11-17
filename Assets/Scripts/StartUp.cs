using System;
using UnityEngine;

public class StartUp : MonoBehaviour
{
    private Server server;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        server = new Server();
        server.Start(5000);
        
        if (Server.ClientConnected == false)
            RunPython.LaunchPythonScript();
    }

    private void OnApplicationQuit()
    {
        if (Server.ClientConnected == true)
            RunPython.StopProcesses();
    }
    
    private void OnDestroy()
    {
        if (Server.ClientConnected == true)
            RunPython.KillProcess();
        
        server.Stop();
        server = null;
    }
}
