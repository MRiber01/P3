using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ResetCP : MonoBehaviour
{
    public List<GameObject> checkPoints = new List<GameObject>();
    private bool checkPointsFound = false;
    
    private GameObject checkPoint1;
    private GameObject checkPoint2;
    private GameObject checkPoint3;
    private GameObject checkPoint4;
    private GameObject checkPoint5;
    
    public bool MaxFlexFound = false;
    public bool StartLocFound = false;
    public bool CP_point3Found = false;
    public bool CP_point4Found = false;
    public bool MaxExtendFound = false;
    
    private void OnTriggerEnter(Collider other)
    {
        if (checkPoints.Count == 0 && !checkPointsFound)
        {
            checkPoints.Add(GameObject.FindGameObjectWithTag("StartLoc"));
            checkPoints.Add(GameObject.FindGameObjectWithTag("MaxFlex"));
            checkPoints.Add(GameObject.FindGameObjectWithTag("CP_pos3"));
            checkPoints.Add(GameObject.FindGameObjectWithTag("CP_pos4"));
            checkPoints.Add(GameObject.FindGameObjectWithTag("MaxExtend"));

            checkPoint1 = checkPoints[1];
            checkPoint2 = checkPoints[0];
            checkPoint3 = checkPoints[2];
            checkPoint4 = checkPoints[3];
            checkPoint5 = checkPoints[4];

            for (int i = 0; i < checkPoints.Count; i++)
            {
                GameObject point = checkPoints[i];
                point.GetComponent<Renderer>().material.color = Color.grey;
            }
            
            checkPointsFound = true;
        }

        if (other.GetComponent<Renderer>().material.color == Color.green)
        {
            UnCheck();
            other.GetComponent<Renderer>().material.color = Color.green;
        }
        
        Check(other, "MaxFlex", MaxFlexFound);
        Check(other, "StartLoc", StartLocFound);
        Check(other ,"CP_pos3", CP_point3Found);
        Check(other ,"CP_pos4", CP_point4Found);
        Check(other, "MaxExtend", MaxExtendFound);
    }

    private void Check(Collider collider, string tag, bool pointBool)
    {
        if (collider.CompareTag(tag) && collider.GetComponent<Renderer>().material.color == Color.grey)
        {
            collider.GetComponent<Renderer>().material.color = Color.green;
            Debug.Log("Turned green " + tag);
        }
        
        if (collider.CompareTag("MaxFlex") || collider.CompareTag("MaxExtend") && collider.GetComponent<Renderer>().material.color == Color.green)
            UnCheck();
    }
    
    private void UnCheck()
    {
        checkPoint1.GetComponent<Renderer>().material.color = Color.grey;
        checkPoint2.GetComponent<Renderer>().material.color = Color.grey;
        checkPoint3.GetComponent<Renderer>().material.color = Color.grey;
        checkPoint4.GetComponent<Renderer>().material.color = Color.grey;
        checkPoint5.GetComponent<Renderer>().material.color = Color.grey;
        
        MaxFlexFound = false;
        StartLocFound = false; 
        CP_point3Found = false; 
        CP_point4Found = false; 
        MaxExtendFound = false;
    }
}
