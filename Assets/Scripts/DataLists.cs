using System;
using System.Collections.Generic;
using UnityEngine;

public class DataLists : MonoBehaviour
{
    public List<float> kneeUserData;
    public List<float> hipUserData;
    public List<float> timeUserData;
    
    //Inset ref data in the squirly brackets :)
    public List<float> kneeReferenceData = new List<float> {0f, 76.9f, 98.9f, 125f, 156f, 177.6f, 145.4f, 127.6f,102.4f};
    public List<float> hipReferenceData = new List<float> {0f, 109.9f, 101.6f, 102.6f, 113.5f, 123f, 109.3f, 105.7f, 100.6f};
    public List<float> timeReferenceData = new List<float> {0f, 2.64f, 1f, 0.46f, 0.49f, 1.12f, 0.93f, 0.12f, 0.54f};

    public void AddToList(float data, string thing)
    {
        if (thing == "knee")
        {
            kneeUserData.Add(data);
        }
        else if (thing == "hip")
        {
            hipUserData.Add(data);
        }
        else if (thing == "time")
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
}
