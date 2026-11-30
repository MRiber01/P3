using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private UserDataCheckPoint userData;
    private DataLists lists;
    public static string findAngleMessage = "";
    private bool CP_Checked = false;
    
    float hipAngle;
    float kneeAngle;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ankle") && CP_Checked == false)
        {
            Debug.Log(other.gameObject.name);
            GetComponent<Renderer>().material.color = Color.green;
            
            CP_Checked = true;
            userData = new UserDataCheckPoint();
            
            DataLists.AddToList(userData.FindAngle("hip"), "hip");
            DataLists.AddToList(userData.FindAngle("knee"), "knee");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        findAngleMessage = "";
    }
    
}
