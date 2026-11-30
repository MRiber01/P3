using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ResetCP : MonoBehaviour
{
    private List<GameObject> checkPoints = new List<GameObject>();
    private bool checkPointsFound = false;
    
    private bool MaxFlexFound = false;
    private bool StartLocFound = false;
    private bool MaxExtendFound = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (checkPoints.Count == 0 && !checkPointsFound)
        {
            for (int i = 0; i < CheckPointController.checkPoints.Length; i++)
            {
                GameObject point = GameObject.Find("CheckPoint(Clone)");
                checkPoints.Add(point);
            }
            checkPointsFound = true;
        }
        
        if (other.CompareTag("StartLoc"))
            StartLocFound = true;
        if (other.CompareTag("MaxFlex"))
            MaxFlexFound = true;
        if (other.CompareTag("MaxExtend"))
            MaxExtendFound = true;
        
        UnCheck(other ,"StartLoc", MaxFlexFound);
        UnCheck(other ,"StartLoc", MaxExtendFound);
    }

    private void UnCheck(Collider collider, string tag, bool prevBool)
    {
        if (collider.CompareTag(tag) && prevBool)
        {
            for (int i = 0; i < checkPoints.Count; i++)
            {
                checkPoints[i].GetComponent<Renderer>().material.color = Color.gray;
                CheckPointScript.SetUnchecked();
            }
        }
    }
}
