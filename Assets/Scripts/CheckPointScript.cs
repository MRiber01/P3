using System;
using UnityEngine;

public class CheckPointScript : MonoBehaviour
{
    public bool CP_Checked = false;
    
    public void Check()
    {
        GetComponent<CheckPointScript>().CP_Checked = true;
        GetComponent<Renderer>().material.color = Color.green;   
    }

    public void Uncheck()
    {
        GetComponent<CheckPointScript>().CP_Checked = false;
        GetComponent<Renderer>().material.color = Color.orangeRed;
    }
}
