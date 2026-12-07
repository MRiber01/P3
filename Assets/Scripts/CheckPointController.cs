using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] private GameObject checkPointPrefab, ankle, knee;
    [SerializeField] private float standardLenght = 650;
    [SerializeField] private float standardCheckPointDistance = 250;
    [SerializeField] private int amountOfCheckPoints = 5;
    
    public static GameObject[] CheckPoints;

    public static bool IsCheckpointsActive = false;
    
    private void CreateCheckPoints()
    {
        //Create the start checkpoint where the user has a 90ish degree angle
        CheckPoints[1] = Instantiate(checkPointPrefab, new Vector3(ankle.transform.position.x, 
            ankle.transform.position.y, ankle.transform.position.z-1), Quaternion.identity);
        CheckPoints[1].tag = "StartLoc";
        
        //Calculate the scale to find the correct length between checkpoints
        Vector3 ankleToKnee = ankle.transform.position - knee.transform.position;
        float scaleDifference = ankleToKnee.magnitude / standardLenght;
        float checkPointDistance = standardCheckPointDistance * scaleDifference;
        
        Debug.Log("Vector Len: "+ankleToKnee.magnitude);
        Debug.Log("CheckPoint Distance: "+checkPointDistance);
        Debug.Log("Scale Diff: "+scaleDifference);
        
        //Create the checkpoint that goes backwards
        Vector3 checkPointBehind = CheckPoints[1].transform.position;
        checkPointBehind.x -= checkPointDistance;
        CheckPoints[0] = Instantiate(checkPointPrefab, checkPointBehind , Quaternion.identity);
        CheckPoints[0].tag = "MaxFlex";
        
        //Creates all the checkpoints ahead
        for (int i = 2; i < amountOfCheckPoints; i++)
        {
            Vector3 nextCheckPoint = CheckPoints[i-1].transform.position;
            nextCheckPoint.x += checkPointDistance;
            CheckPoints[i] = Instantiate(checkPointPrefab, nextCheckPoint, Quaternion.identity);
        }
        CheckPoints[2].tag = "CP_pos3";
        CheckPoints[3].tag = "CP_pos4";
        CheckPoints[4].tag = "MaxExtend";
        
        AnkleScript.LastHitCheckpoint = CheckPoints[1];
        IsCheckpointsActive = true;
    }
    
    public static void UncheckAll()
    {
        foreach (var checkpoint in CheckPoints)
        {
            checkpoint.GetComponent<CheckPointScript>().Uncheck();
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        CheckPoints = new GameObject[amountOfCheckPoints];
        IsCheckpointsActive = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetMouseButtonUp(1))
        {
            CreateCheckPoints();
            FBReplayController.startRecording();
        }
    }
}
