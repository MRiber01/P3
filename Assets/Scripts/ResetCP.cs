using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ResetCP : MonoBehaviour
{
    private List<GameObject> checkPoints = new List<GameObject>();
    
    
    private bool checkPointsFound = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (checkPoints.Count == 0 && !checkPointsFound)
        {
            for (int i = 0; i < CheckPointController.checkPoints.Length; i++)
            {
                GameObject point = GameObject.Find("CheckPoint(Clone)");
                checkPoints.Add(point);
            }
        }
        
        if (other.CompareTag("StartLoc") || other.CompareTag("MaxFlex") || other.CompareTag("MaxExtend"))
        {
            for (int i = 0; i < checkPoints.Count; i++)
            {
                checkPoints[i].GetComponent<Renderer>().material.color = Color.gray;
                CheckPointScript.SetUnchecked();
                //Debug.Log(other.gameObject.tag);
            }
        }
    }
}
