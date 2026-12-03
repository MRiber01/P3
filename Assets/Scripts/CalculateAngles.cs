using UnityEngine;

public class CalculateAngles
{
    
    private static GameObject CheckActive(string pointType)
    {
        GameObject point = null;
        if (GameObject.Find(pointType) != null)
        { 
            point = GameObject.FindGameObjectWithTag(pointType);
        }

        return point;
    }
    
    public static float FindAngle(string angleType)
    {
        GameObject point1 = null;
        GameObject point2 = null;
        GameObject point3 = null;
        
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

        float angle = 0;
        if (point1 != null && point2 != null && point3 != null)
        {
            Vector3 vector1 = point2.transform.position - point3.transform.position;
            Vector3 vector2 = point2.transform.position - point1.transform.position;
            angle = Vector3.Angle(vector1, vector2);
        }
        
        Debug.Log(angleType + " angle: " + angle);
        return angle;
    }
}
