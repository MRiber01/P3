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
            Vector3 vector = point3.transform.position - point2.transform.position;
            angle = Vector3.Angle(vector, point1.transform.position);
            
            /*
            switch (angleType)
            {
                case "hip":
                    angle -= 180;
                    break;
                case "knee":
                    angle -= 90;
                    break;
            }
            */
        }
        
        Debug.Log(angleType + " angle: " + angle);
        return angle;
    }
}
