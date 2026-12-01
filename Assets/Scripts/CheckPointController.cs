using UnityEngine;

public class CheckPointController : MonoBehaviour
{
    [SerializeField] GameObject checkPointPrefabAsset;
    [SerializeField] private float standardLenght = 650;
    [SerializeField] private float standardCheckPointDistance = 250;
    [SerializeField] static private int amountOfCheckPoints = 5;
    private static GameObject checkPointPrefab;
    
    public GameObject Ankle;
    public GameObject Knee;
    public GameObject Hip;
    public GameObject Shoulder;
    
    public static GameObject[] checkPoints;
    
    void CreateCheckPoints()
    {
        checkPoints[1] = Instantiate(checkPointPrefabAsset, new Vector3(Ankle.transform.position.x, 
            Ankle.transform.position.y, Ankle.transform.position.z-1), Quaternion.identity);
        
        Vector3 ankleToKnee = Ankle.transform.position - Knee.transform.position;
        float scaleDifference = ankleToKnee.magnitude / standardLenght;
        float checkPointDistance = standardCheckPointDistance * scaleDifference;
        
        Debug.Log("Vector Len: "+ankleToKnee.magnitude);
        Debug.Log("CheckPoint Distance: "+checkPointDistance);
        Debug.Log("Scale Diff: "+scaleDifference);
        
        Vector3 checkPointBehind = checkPoints[1].transform.position;
        checkPointBehind.x -= checkPointDistance;
        checkPoints[0] = Instantiate(checkPointPrefabAsset, checkPointBehind , Quaternion.identity);
        
        for (int i = 2; i < amountOfCheckPoints; i++)
        {
            Vector3 nextCheckPoint = checkPoints[i-1].transform.position;
            nextCheckPoint.x += checkPointDistance;
            checkPoints[i] = Instantiate(checkPointPrefabAsset, nextCheckPoint, Quaternion.identity);
        }
        
        DataLists.startpos = checkPoints[1].transform.position.x;
        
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
        checkPointPrefab = checkPointPrefabAsset;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonUp(1))
        {
            CreateCheckPoints();
        }
    }

    public static void scalePointDistance(float maxXPos, GameObject checkPoint1, GameObject checkPoint2, GameObject checkPoint3, GameObject checkPoint4, GameObject checkPoint5)
    {
        float distance = maxXPos - DataLists.startpos;
        float newDistance = distance / 4;
        float doubledDistance = newDistance * 1.3f;
        
        checkPoint1.transform.position = new Vector3(DataLists.startpos - doubledDistance, checkPoint1.transform.position.y, checkPoint1.transform.position.z);
        checkPoint2.transform.position = new Vector3(DataLists.startpos, checkPoint2.transform.position.y, checkPoint2.transform.position.z);
        checkPoint3.transform.position = new Vector3(maxXPos - doubledDistance - doubledDistance, checkPoint3.transform.position.y, checkPoint3.transform.position.z);
        checkPoint4.transform.position = new Vector3(maxXPos - doubledDistance, checkPoint4.transform.position.y, checkPoint4.transform.position.z);
        checkPoint5.transform.position = new Vector3(maxXPos, checkPoint5.transform.position.y, checkPoint5.transform.position.z);
    }
}
