using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] private GameObject checkPointPrefab, ankle, knee;
    [SerializeField] private float standardLenght = 650;
    [SerializeField] private float standardCheckPointDistance = 250;
    [SerializeField] private int amountOfCheckPoints = 5;
    
    public static GameObject[] checkPoints;

    public static bool IsCheckpointsActive = false;
    
    private void CreateCheckPoints()
    {
        //Create the start checkpoint where the user has a 90ish degree angle
        checkPoints[1] = Instantiate(checkPointPrefab, new Vector3(ankle.transform.position.x, 
            ankle.transform.position.y, ankle.transform.position.z-1), Quaternion.identity);
        checkPoints[1].tag = "StartLoc";
        
        //Calculate the scale to find the correct length between checkpoints
        Vector3 ankleToKnee = ankle.transform.position - knee.transform.position;
        float scaleDifference = ankleToKnee.magnitude / standardLenght;
        float checkPointDistance = standardCheckPointDistance * scaleDifference;
        
        Debug.Log("Vector Len: "+ankleToKnee.magnitude);
        Debug.Log("CheckPoint Distance: "+checkPointDistance);
        Debug.Log("Scale Diff: "+scaleDifference);
        
        //Create the checkpoint that goes backwards
        Vector3 checkPointBehind = checkPoints[1].transform.position;
        checkPointBehind.x -= checkPointDistance;
        checkPoints[0] = Instantiate(checkPointPrefab, checkPointBehind , Quaternion.identity);
        checkPoints[0].tag = "MaxFlex";
        
        //Creates all the checkpoints ahead
        for (int i = 2; i < amountOfCheckPoints; i++)
        {
            Vector3 nextCheckPoint = checkPoints[i-1].transform.position;
            nextCheckPoint.x += checkPointDistance;
            checkPoints[i] = Instantiate(checkPointPrefab, nextCheckPoint, Quaternion.identity);
        }
        checkPoints[2].tag = "CP_pos3";
        checkPoints[3].tag = "CP_pos4";
        checkPoints[4].tag = "MaxExtend";
        
        AnkleScript.LastHitCheckpoint = checkPoints[1];
        IsCheckpointsActive = true;
    }

    public static void UncheckAll()
    {
        foreach (var checkpoint in checkPoints)
        {
            checkpoint.GetComponent<CheckPointScript>().Uncheck();
        }
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        checkPoints = new GameObject[amountOfCheckPoints];
        IsCheckpointsActive = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetMouseButtonUp(1))
        {
            CreateCheckPoints();
        }
    }
}
