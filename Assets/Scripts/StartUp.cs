using UnityEngine;

public class StartUp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Server server = new Server();
        server.Start(5000);
    }
}
