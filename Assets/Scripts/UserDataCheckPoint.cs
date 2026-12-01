using System;
using System.Collections.Generic;
using UnityEngine;

public class UserDataCheckPoint
{
    GameObject point1;
    GameObject point2;
    GameObject point3;

    private float angle;
    GameObject point;

    static float currTime;
    static bool point1BoolTime = false;
    static bool point2BoolTime = false;
    static float point1Time;
    static float point2Time;
    public static float timeBetweenPoints = 0f;
    
    static float maxDist;

    private GameObject CheckActive(string pointType)
    {
        if (GameObject.Find(pointType) != null)
        { 
            point = GameObject.FindGameObjectWithTag(pointType);
        }
        else
        {
            point = null;
        }

        return point;
    }
    
    public float FindAngle (string angleType)
    {
        switch (angleType)
        {
            case "hip":
                point1 = CheckActive("Shoulder");
                point2 = CheckActive("Hip");
                point3 = CheckActive("Knee");
                break;
            
            case "knee":
                point1 = CheckActive("Hip");
                point2 = CheckActive("Knee");
                point3 = CheckActive("Ankle");
                break;
        }
        
        if (point1 != null && point2 != null && point3 != null)
        {
            Vector3 vector1 = point2.transform.position - point3.transform.position;
            Vector3 vector2 = point2.transform.position - point1.transform.position;
            angle = Vector3.Angle(vector1, vector2);
        }
        
        Debug.Log(angleType + " angle: " + angle);
        return angle;
    }

    private static int Point1Index(GameObject point1, List<GameObject> points)
    {
        int point1Index = points.IndexOf(point1);
        return point1Index;
    }

    public static void FindIndexNTime(GameObject point1, List<GameObject> points, float point1Time, float point2Time)
    {
        GameObject point2 = new GameObject();
        int point1Index = Point1Index(point1, points);

        switch (point1Index)
        {
            default:
                point2 = points[point1Index];
                break;
            
            case 4:
                point2 = points[point1Index - 1];
                break;
                
            case 3:
                if (DistNTime.increasing)
                    point2 = points[point1Index + 1];
                else if (!DistNTime.increasing)
                    point2 = points[point1Index - 1];
                break;
            
            case 2:
                if (DistNTime.increasing)
                    point2 = points[point1Index + 1];
                else if (!DistNTime.increasing)
                    point2 = points[point1Index - 1];
                break;
            
            case 1:
                if (DistNTime.increasing)
                    point2 = points[point1Index + 1];
                else if (!DistNTime.increasing)
                    point2 = points[point1Index - 1];
                break;
            
            case 0:
                point2 = points[point1Index + 1];
                break;
        }
        int point2Index = points.IndexOf(point2);
        
        if (point1Time >= 0 && point2Time >= 0)
        {
            DataLists.AddToList(FindTotalTime(point1Time, point2Time), "time");
        }
    }

    private static float FindTotalTime(float time1, float time2)
    {
        currTime += Time.deltaTime;
        if (point1BoolTime && point2BoolTime)
        {
            timeBetweenPoints = time2 - time1;
            point1BoolTime = false;
            point2BoolTime = false;
            FindPoint1Time();
        }
        return timeBetweenPoints;
    }
    
    public static float FindPoint1Time()
    {
        if (!point1BoolTime)
        {
            point1Time = currTime;
            point1BoolTime = true;
        }
        return point1Time;
    }
    
    public static float FindPoint2Time()
    {
        if (!point2BoolTime && point1BoolTime && currTime > point1Time)
        {
            point2Time = currTime;
            point2BoolTime = true;
        }
        return point2Time;
    }

    public static float UpdateMaxDistance(float maxDistance, GameObject anklePoint)
    {
        if (maxDistance > maxDist && maxDistance <= maxDist + 100)
        {
            maxDist = maxDistance;
            DataLists.SetMaxXPos(anklePoint.transform.position.x);
        }
        return maxDist;
    }
    
    public static void SaveMaxDistance (float maxDistance, float currentDistance)
    {
        if (maxDistance > 150f && currentDistance < 0f)
        {
            DataLists.SetMaxDistance(maxDistance);
        }
    }
}
