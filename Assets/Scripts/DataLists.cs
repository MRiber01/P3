using System;
using System.Collections.Generic;
using UnityEngine;

public class DataLists : MonoBehaviour
{   
    private static List<float> kneeUserData;
    private static List<float> hipUserData;
    private static List<float> timeUserData;
    
    //Inset ref data in the squirly brackets :)
    public List<float> kneeReferenceData;
    public List<float> hipReferenceData;
    public List<float> timeReferenceData;

    public static float maxDistance;
    public static float maxXPosition;
    public static float startpos;
    
    private void Start()
    {
        kneeReferenceData = new List<float> {76.3f, 101.3f, 122.8f, 150.2f, 177.6f, 148.6f, 119.3f, 101f};
        hipReferenceData = new List<float> {109.4f, 101.6f, 102f, 110.9f, 123f, 110.9f, 104.2f,100.6f};
        timeReferenceData = new List<float> { 2.6f, 1.17f, 0.36f, 0.44f, 1.23f, 0.9f, 0.3f, 0.47f };
        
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
