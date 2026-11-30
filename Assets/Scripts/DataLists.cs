using System;
using System.Collections.Generic;
using UnityEngine;

public class DataLists : MonoBehaviour
{
    public List<float> kneeUserData;
    public List<float> hipUserData;
    public List<float> timeUserData;
    
    //Inset ref data in the squirly brackets :)
    public List<float> kneeReferenceData = new List<float> {0f};
    public List<float> hipReferenceData = new List<float> {0f};
    public List<float> timeReferenceData = new List<float> {0f};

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
