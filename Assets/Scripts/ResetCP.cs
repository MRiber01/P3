using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class ResetCP : MonoBehaviour
{
    public static List<GameObject> checkPoints = new List<GameObject>();
    public static bool checkPointsFound = false;
    
    private GameObject checkPoint1;
    private GameObject checkPoint2;
    private GameObject checkPoint3;
    private GameObject checkPoint4;
    private GameObject checkPoint5;
    
    private bool MaxFlexFound = false;
    private bool StartLocFound = false;
    private bool CP_point3Found = false;
    private bool CP_point4Found = false;
    private bool MaxExtendFound = false;
    
    public static GameObject lastHitPoint = null;
    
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
        
        lastHitPoint = GameObject.FindGameObjectWithTag(other.tag);

        if (other.GetComponent<Renderer>().material.color == Color.green)
        {
            UnCheck(other);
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
            collider.GetComponent<Renderer>().material.color = Color.green;
        
        if (collider.CompareTag("MaxFlex") || collider.CompareTag("MaxExtend") && collider.GetComponent<Renderer>().material.color == Color.green)
            UnCheck(collider);

        if (collider.CompareTag("StartLoc") && DataLists.maxDistance >= 100)
            CheckPointController.scalePointDistance(DataLists.maxXPosition, DataLists.maxDistance, checkPoint1, checkPoint2, checkPoint3, checkPoint4, checkPoint5);
    }
    
    private void UnCheck(Collider collider)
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
        
        if (collider.CompareTag("MaxFlex"))
        {
            checkPoint1.GetComponent<Renderer>().material.color = Color.green;
            MaxFlexFound = true;
        }
        else if (collider.CompareTag("MaxExtend"))
        {
            checkPoint5.GetComponent<Renderer>().material.color = Color.green;
            MaxExtendFound = true;
        }
    }
}
