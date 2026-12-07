using System;
using System.Linq;
using UnityEngine;

public class AnkleScript : MonoBehaviour
{
    public static GameObject LastHitCheckpoint;
    public static bool IsIncreasing = true;

    private float timeSinceLastCheckpoint;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        //Check if checkpoints exist
        if (!CheckPointController.IsCheckpointsActive)
        {
            return;
        }
        
        timeSinceLastCheckpoint += Time.deltaTime;
        
        //Current distance from start position
        float distanceFromStart = transform.position.x - CheckPointController.CheckPoints[1].transform.position.x;
        //Last hit checkpoints distance from start position
        float lastDistanceFromStart = LastHitCheckpoint.transform.position.x - CheckPointController.CheckPoints[1].transform.position.x;

        //Check if user is moving forwards or backwards
        if (distanceFromStart > lastDistanceFromStart)
        {
            IsIncreasing = true;
        }
        else
        {
            IsIncreasing = false;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        CheckPointScript checkPointScript = other.gameObject.GetComponent<CheckPointScript>();
        if (checkPointScript.CP_Checked)
        {
            if (!IsIncreasing)
            {
               CheckPointController.UncheckAll();
               checkPointScript.Check();
            }
            return;
        }
        
        if (other.CompareTag("MaxFlex") || other.CompareTag("MaxExtend"))
        {
            CheckPointController.UncheckAll();
        }
        
        other.GetComponent<CheckPointScript>().Check();
        LastHitCheckpoint = other.gameObject;
        
        DataLists.AddToList(CalculateAngles.FindAngle("hip"), "hip");
        DataLists.AddToList(CalculateAngles.FindAngle("knee"), "knee");
        DataLists.AddToList(timeSinceLastCheckpoint, "time");
        Scoring.CalculateScore();
        
        Debug.Log("Knee: "+DataLists.kneeUserData.Last());
        Debug.Log("Hip: "+DataLists.hipUserData.Last());
        Debug.Log("Time: "+DataLists.timeUserData.Last());
        
        timeSinceLastCheckpoint = 0;
    }
}
