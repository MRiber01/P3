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
    }

    void FixedUpdate()
    {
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
        server.Stop();
        server = null;
    }
}
