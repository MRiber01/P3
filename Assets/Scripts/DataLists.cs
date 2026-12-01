using System;
using System.Collections.Generic;
using UnityEngine;

public class DataLists : MonoBehaviour
{   
    private static List<float> kneeUserData;
    private static List<float> hipUserData;
    private static List<float> timeUserData;
    
    //Inset ref data in the squirly brackets :)
    public List<float> kneeReferenceData = new List<float> {0f};
    public List<float> hipReferenceData = new List<float> {0f};
    public List<float> timeReferenceData = new List<float> {0f};

    public static float maxDistance;
    public static float maxXPosition;
    
    private void Start()
    {
        kneeUserData = new List<float> ();
        hipUserData = new List<float> ();
        timeUserData = new List<float> ();
    }

    public static void AddToList(float data, string thing)
    {
        if (thing == "knee" && data != 0)
        {
            kneeUserData.Add(data);
        }
        else if (thing == "hip" && data != 0)
        {
            hipUserData.Add(data);
        }
        else if (thing == "time" && data != 0)
        {
            timeUserData.Add(data);
        }
    }

    public void ResetLists()
    {
        kneeUserData.Clear();
        hipUserData.Clear();
        timeUserData.Clear();
    }
    
    public static void SetMaxDistance (float data)
    {
        maxDistance = data;
    }
    
    public static void SetMaxXPos (float data)
    {
        maxXPosition = data;
    }
}
