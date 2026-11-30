using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private UserDataCheckPoint userData;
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
            hipAngle = userData.FindAngle("hip");
            kneeAngle = userData.FindAngle("knee");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        findAngleMessage = "";
    }
    
}
