using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] GameObject checkPointPrefab;
    [SerializeField] private float standardLenght = 650;
    [SerializeField] private float standardCheckPointDistance = 250;
    [SerializeField] private int amountOfCheckPoints = 5;
    
    public GameObject Ankle;
    public GameObject Knee;
    public GameObject Hip;
    public GameObject Shoulder;
    
    public static GameObject[] checkPoints;
    
    void CreateCheckPoints()
    {
        checkPoints[1] = Instantiate(checkPointPrefab, new Vector3(Ankle.transform.position.x, 
            Ankle.transform.position.y, Ankle.transform.position.z-1), Quaternion.identity);
        
        Vector3 ankleToKnee = Ankle.transform.position - Knee.transform.position;
        float scaleDifference = ankleToKnee.magnitude / standardLenght;
        float checkPointDistance = standardCheckPointDistance * scaleDifference;
        
        Debug.Log("Vector Len: "+ankleToKnee.magnitude);
        Debug.Log("CheckPoint Distance: "+checkPointDistance);
        Debug.Log("Scale Diff: "+scaleDifference);
        
        Vector3 checkPointBehind = checkPoints[1].transform.position;
        checkPointBehind.x -= checkPointDistance;
        checkPoints[0] = Instantiate(checkPointPrefab, checkPointBehind , Quaternion.identity);
        
        for (int i = 2; i < amountOfCheckPoints; i++)
        {
            Vector3 nextCheckPoint = checkPoints[i-1].transform.position;
            nextCheckPoint.x += checkPointDistance;
            checkPoints[i] = Instantiate(checkPointPrefab, nextCheckPoint, Quaternion.identity);
        }
        
        checkPoints[0].tag = "MaxFlex";
        checkPoints[1].tag = "StartLoc";
        checkPoints[2].tag = "CP_pos3";
        checkPoints[3].tag = "CP_pos4";
        checkPoints[4].tag = "MaxExtend";
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        checkPoints = new GameObject[amountOfCheckPoints];
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonUp(1))
        {
            CreateCheckPoints();
        }
    }

    public void scalePointDistance(float distance)
    {
        float newDistance = distance / 4;
        
        for (int i = 2; i < amountOfCheckPoints; i++)
        {
            Vector3 nextCheckPoint = checkPoints[i-1].transform.position;
            nextCheckPoint.x += newDistance;
            checkPoints[i] = Instantiate(checkPointPrefab, nextCheckPoint, Quaternion.identity);
        }
    }
}
