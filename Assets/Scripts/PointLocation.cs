using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public class PointLocation : MonoBehaviour
{
    public Camera exerciseCamera;
    public GameObject Ankle;
    public GameObject Knee;
    public GameObject Hip;
    public GameObject Shoulder;
    
    public LineRenderer AK_line;
    public LineRenderer KH_line;
    public LineRenderer HS_line;
    
    public List<float> koordinateArray;
    
    void Start()
    {
        exerciseCamera.transform.position = new Vector3(1280, -720, 1200);
        /*
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Camera.main.transform.position = new Vector3(867, -490, 1169);
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            exerciseCamera.transform.position = new Vector3(1280, -720, 120);
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            exerciseCamera.transform.position = new Vector3(1280, -782, 1169);
        */
        koordinateArray = new List<float>{0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f};
    }
    
    void Update()
    {
        if (Server.ClientConnected == true && Server.listOfXY != null)
        {
            koordinateArray = Server.listOfXY;
        }
        
        SetPos(koordinateArray[0], koordinateArray[1], Ankle);
        SetPos(koordinateArray[2], koordinateArray[3], Knee);
        SetPos(koordinateArray[4], koordinateArray[5], Hip);
        SetPos(koordinateArray[6], koordinateArray[7], Shoulder);
        
        DrawLine(Ankle, Knee, AK_line);
        DrawLine(Knee, Hip, KH_line);
        DrawLine(Hip, Shoulder, HS_line);
    }
    
    void SetPos(float x, float y, GameObject Point)
    {
        if (x == 0f || y == 0f || x.ToString() == "None" || y.ToString() == "None" && Point.activeSelf)
            Point.SetActive(false);
        else
        {
            Point.SetActive(true);
            x = scalePointPlacement(x);
            y = scalePointPlacement(y);
            Point.transform.localPosition = new Vector3(x, -y, Point.transform.position.z);   
        }
    }
    
    void DrawLine(GameObject startPoint, GameObject endPoint, LineRenderer line)
    {
        line.enabled = false;
        
        if (startPoint.activeSelf && endPoint.activeSelf)
        {
            Vector3 StartPos = startPoint.transform.localPosition;
            Vector3 EndPos = endPoint.transform.localPosition;
            
            if (StartPos.x != 0 || StartPos.y != 0 && EndPos.x != 0 || EndPos.y != 0)
            {
                line.enabled = true;
                line.SetPosition(0, StartPos);
                line.SetPosition(1, EndPos);
            }
            else
                line.enabled = false;
        }
    }

    float scalePointPlacement(float point)
    {
        float scale = 10;
        float newPoint = point; 
        newPoint = point * scale;
        
        return newPoint;
    }
    
}
