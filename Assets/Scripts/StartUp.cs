using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartUp : MonoBehaviour
{
    private Server server;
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
        if (Input.GetKeyDown(KeyCode.R))
            FBReplayController.stopRecording();
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            nextSceneMessage = "New scene";
            print(nextSceneMessage);
            StartCoroutine(NextScene());
        }
    }

    private void OnApplicationQuit()
    {
        if (Server.ClientConnected == true)
            RunPython.StopProcesses();

        if (server != null)
        {
            server.Stop();
            server = null;
        }
    }
    
    public void OnDestroy()
    {
        if (Server.ClientConnected == true) 
            RunPython.KillProcess();

        if (server != null)
        {
            server.Stop();
            server = null;
        }
    }

    private IEnumerator NextScene()
    {
        FBReplayController.stopRecording();
        yield return new WaitUntil(() => Server.ClientConnected == false);
        SceneManager.LoadScene("AfterSession");
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "AfterSession");
        StopCoroutine(NextScene());
    }
}
