using System;
using System.Collections.Generic;
using UnityEngine;

public class DataLists : MonoBehaviour
{
    public List<float> kneeUserData;
    public List<float> kneeReferenceData;
    
    public List<float> hipUserData;
    public List<float> hipReferenceData;
    
    public List<float> timeUserData;
    public List<float> timeReferenceData;

    public void AddToList(float data, string entity, string thing)
    {
        switch (entity)
        {
            case "user":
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
                break;
            
            case "ref":
                if (thing == "knee")
                {
                    kneeReferenceData.Add(data);
                }
                else if (thing == "hip")
                {
                    hipReferenceData.Add(data);
                }
                else if (thing == "time")
                {
                    timeReferenceData.Add(data);
                }
                break;
        }
    }

    private void ResetLists()
    {
        kneeUserData.Clear();
        kneeReferenceData.Clear();
        hipUserData.Clear();
        hipReferenceData.Clear();
        timeUserData.Clear();
        timeReferenceData.Clear();
    }
}
