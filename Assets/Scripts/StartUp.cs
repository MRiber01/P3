using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartUp : MonoBehaviour
{
    public static Server server;
    public static string nextSceneMessage = "";
    
    void Start()
    {
        server = new Server();
        server.Start(5000);
        
        if (Server.ClientConnected == false)
            RunPython.LaunchPythonScript();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            nextSceneMessage = "New scene";
            print(nextSceneMessage);
            
            StartCoroutine(NextScene());
        }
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

    private IEnumerator NextScene()
    {
        yield return new WaitUntil(() => server == null);
        print("done");
        SceneManager.LoadScene("AfterSession");
    }
}
