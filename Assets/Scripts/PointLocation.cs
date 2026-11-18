using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class PointLocation : MonoBehaviour
{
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
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            Camera.main.transform.position = new Vector3(867, -490, 1169);
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            Camera.main.transform.position = new Vector3(536, -363, 1169);
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            Camera.main.transform.position = new Vector3(536, -363, 1169);

        koordinateArray = new List<float> { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f };
    }
    
    void Update()
    {
        if (Server.ClientConnected == true)
        {
            koordinateArray = Server.listOfXY;
        }

        if (koordinateArray.Count != 8)
        {
            for (int i = 0; i < 8; i++)
            {
                print(koordinateArray[i]);
                koordinateArray[i] = 0f;
            }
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
        if (x == 0f || y == 0f && Point.activeSelf)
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
        float scale = 7;
        float newPoint = point;
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            newPoint = point + 1;
            newPoint *= scale;
        }
        
        return newPoint;
    }
    
}
