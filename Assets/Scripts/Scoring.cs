using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public static class Scoring
{
    private static float kneeAngleWeight = 1f;
    private static float hipAngleWeight = 1f;
    private static float timeWeight = 1f;

    private static float weightedScore;
    private static float baseScore = kneeAngleWeight + hipAngleWeight + timeWeight;
    private static float deviatedScore;
    private static float finalScore;
    
    private static List<float> finalScores = new List<float>();
    private static List<float> kneeDeviationScores = new List<float>();
    private static List<float> hipDeviationScores = new List<float>();
    private static List<float> timeDeviationScores = new List<float>();
    
    
    public static void InitiateScoring()
    {
        int index = DataLists.kneeUserData.Count-1;
        
        float userKneeData = DataLists.kneeUserData[index];
        float userHipData = DataLists.hipUserData[index];
        float userTimeData = DataLists.timeUserData[index];

        int refDataIndex = FindRefDataIndex();
        float refKneeData = DataLists.kneeReferenceData[refDataIndex];
        float refHipData = DataLists.hipReferenceData[refDataIndex];
        float refTimeData = DataLists.timeReferenceData[refDataIndex];
        
        kneeDeviationScores.Add(userKneeData/refKneeData);
        hipDeviationScores.Add(userHipData/refHipData);
        timeDeviationScores.Add(userTimeData/refTimeData);
        
        weightedScore = kneeAngleWeight * kneeDeviationScores.Last()
            + hipAngleWeight * hipDeviationScores.Last()
            + timeWeight* timeDeviationScores.Last();

        deviatedScore = (weightedScore / baseScore) * 100;
        finalScore = Mathf.Abs(100-deviatedScore);
        
        finalScores.Add(finalScore);

    }

    private static int FindRefDataIndex()
    {
        int index = -1;
        int refDataIndex;

        for (int i = 0; i < CheckPointController.CheckPoints.Length; i++)
        {
            if (CheckPointController.CheckPoints[i] == AnkleScript.LastHitCheckpoint)
            {
                index = i;
            }
        }

        if (AnkleScript.IsIncreasing)
        {
            refDataIndex = index;
        }
        else
        {
            refDataIndex = index+4;
        }
        
        return refDataIndex;

    }
    
}
