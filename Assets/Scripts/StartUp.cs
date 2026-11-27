using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartUp : MonoBehaviour
{
    public static Server server;
    void Start()
    {
        server = new Server();
        server.Start(5000);
        
        if (Server.ClientConnected == false)
            RunPython.LaunchPythonScript();
    }
    
    private void OnApplicationQuit()
    {
        //if (Server.ClientConnected == true) RunPython.StopProcesses();
    }
    
    public static void OnDestroy()
    {
        if (Server.ClientConnected == true) 
            RunPython.KillProcess();
        
        server.Stop();
        server = null;
    }
}
