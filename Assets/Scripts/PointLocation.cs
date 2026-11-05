using System;
using System.Collections.Generic;
using UnityEngine;

public class PointLocation : MonoBehaviour
{
    private GameObject Ankle;
    private GameObject Knee;
    private GameObject Hip;
    private GameObject Shoulder;
    
    public List<float> koordinateArray;
    
    void Start()
    {
        Ankle = GameObject.FindWithTag("Ankle");
        Knee = GameObject.FindWithTag("Knee");
        Hip = GameObject.FindWithTag("Hip");
        Shoulder = GameObject.FindWithTag("Shoulder");
        
        koordinateArray = new List<float>();
    }
    
    void Update()
    {
        if (Server.ClientConnected == true)
            koordinateArray = Server.listOfXY;
        else
        {
            for (int i = 0; i < 8; i++)
            {
                koordinateArray.Add(0);
            }
        }
            
        SetPos(koordinateArray[0], koordinateArray[1], Ankle);
        SetPos(koordinateArray[2], koordinateArray[3], Knee);
        SetPos(koordinateArray[4], koordinateArray[5], Hip);
        SetPos(koordinateArray[6], koordinateArray[7], Shoulder);
    }
    
    void SetPos(float x, float y, GameObject Point)
    {
        if (x == 0 || y == 0)
            Point.SetActive(false);
        else
        {
            Point.SetActive(true);
            Point.transform.position = new Vector3(x, -y, Point.transform.position.z);   
        }
    }
}
