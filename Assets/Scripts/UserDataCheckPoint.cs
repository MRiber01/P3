using System;
using System.Collections.Generic;
using UnityEngine;

public class UserDataCheckPoint
{
    GameObject point1;
    GameObject point2;
    GameObject point3;

    private float angle;
    GameObject point;

    private GameObject CheckActive(string pointType)
    {
        if (GameObject.Find(pointType) != null)
        { 
            point = GameObject.FindGameObjectWithTag(pointType);
        }
        else
        {
            point = null;
        }

        return point;
    }
    
    public float FindAngle (string angleType)
    {
        switch (angleType)
        {
            case "hip":
                point1 = CheckActive("Shoulder");
                point2 = CheckActive("Hip");
                point3 = CheckActive("Knee");
                break;
            
            case "knee":
                point1 = CheckActive("Hip");
                point2 = CheckActive("Knee");
                point3 = CheckActive("Ankle");
                break;
        }
        
        if (point1 != null && point2 != null && point3 != null)
        {
            Vector3 vector1 = point2.transform.position - point3.transform.position;
            Vector3 vector2 = point2.transform.position - point1.transform.position;
            angle = Vector3.Angle(vector1, vector2);
        }
        
        Debug.Log(angleType + " angle: " + angle);
        return angle;
    }

    public void FindTime()
    {
        
    }
}
