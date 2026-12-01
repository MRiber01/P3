using System;
using UnityEngine;

public class DistNTime : MonoBehaviour
{
    Vector3 pointLocation;
    Vector3 startPointLocation;
    private float lastX_distFromStart;
    public static float X_distFromStart = 0f;
    public static bool increasing;

    private float time1;
    private float time2;

    void Update()
    {
        pointLocation = gameObject.transform.position;

        if (ResetCP.checkPointsFound)
        {
            float dist = UserDataCheckPoint.UpdateMaxDistance(X_distFromStart, gameObject);
            UserDataCheckPoint.SaveMaxDistance(dist, X_distFromStart);
            
            X_distFromStart = pointLocation.x - startPointLocation.x;
            startPointLocation = GameObject.FindGameObjectWithTag("StartLoc").transform.position;
            
            if (lastX_distFromStart < X_distFromStart)
                increasing = true;
            else if (lastX_distFromStart > X_distFromStart)
                increasing = false;
            
            lastX_distFromStart = X_distFromStart;
        }
        
        if (ResetCP.checkPointsFound)
            UserDataCheckPoint.FindIndexNTime(ResetCP.lastHitPoint, ResetCP.checkPoints, time1, time2);
    }

    private void OnTriggerEnter(Collider other)
    {
        time1 = UserDataCheckPoint.FindPoint1Time();
        time2 = UserDataCheckPoint.FindPoint2Time();
    }
}
