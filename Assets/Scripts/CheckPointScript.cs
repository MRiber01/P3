using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    private UserDataCheckPoint userData;
    private DataLists lists;
    public bool CP_Checked = false;
    
    private float hipAngle;
    private float kneeAngle;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ankle") && CP_Checked == false)
        {
            Check();
            userData = new UserDataCheckPoint();
            
            DataLists.AddToList(userData.FindAngle("hip"), "hip");
            DataLists.AddToList(userData.FindAngle("knee"), "knee");
        }
    }
    
    public void Check()
    {
        GetComponent<CheckPointScript>().CP_Checked = true;
        GetComponent<Renderer>().material.color = Color.green;   
    }

    public void Uncheck()
    {
        GetComponent<CheckPointScript>().CP_Checked = false;
        GetComponent<Renderer>().material.color = Color.grey;
    }
}
