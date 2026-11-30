using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private UserDataCheckPoint userData;
    public static string findAngleMessage = "";
    
    private void Start()
    {
        userData = new UserDataCheckPoint();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ankle"))
        {
            Debug.Log(other.gameObject.name);
            GetComponent<Renderer>().material.color = Color.green;
            
            findAngleMessage = "Find angle";
            
        }
    }
    
}
