using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Unity.VisualScripting;

public static class Scoring
{
    private static float kneeAngleWeight = 1.5f;
    private static float hipAngleWeight = 1.2f;
    private static float timeWeight = 0.3f;

    private static float weightedScore;
    private static float baseScore = kneeAngleWeight + hipAngleWeight + timeWeight;
    private static float deviatedScore;
    private static float finalScore;
    
    private static List<float> finalScores = new List<float>();
    private static List<float> kneeDeviationScores = new List<float>();
    private static List<float> hipDeviationScores = new List<float>();
    private static List<float> timeDeviationScores = new List<float>();
    
    public static void CalculateScore()
    {
        int userDataIndex = DataLists.kneeUserData.Count-1;
        
        float userKneeData = DataLists.kneeUserData[userDataIndex];
        float userHipData = DataLists.hipUserData[userDataIndex];
        float userTimeData = DataLists.timeUserData[userDataIndex];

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
        
        Debug.Log("Score: "+finalScore);
        Debug.Log("KneeDeviation "+kneeDeviationScores.Last());
        Debug.Log("HipDeviation "+hipDeviationScores.Last());
        Debug.Log("TimeDeviation "+timeDeviationScores.Last());
        finalScores.Add(finalScore);
        
        GameObject.FindGameObjectWithTag("FeedbackController").GetComponent<FeedbackController>().GiveVisualFeedback(finalScore);
        GameObject.FindGameObjectWithTag("FeedbackController").GetComponent<FeedbackController>().GiveCorrectionFeedback(
            kneeDeviationScores.Last(),
            hipDeviationScores.Last(),
            timeDeviationScores.Last());

    }

    private static int FindRefDataIndex()
    {
        int refDataIndex;

        int index = Array.IndexOf(CheckPointController.CheckPoints, AnkleScript.LastHitCheckpoint);

        if (AnkleScript.IsIncreasing)
        {
            refDataIndex = index;
        }
        else
        {
            refDataIndex = index switch
            {
                0 => 0,
                1 => 7,
                2 => 6,
                3 => 5,
                4 => 4,
                _ => -1
            };
        }
        
        return refDataIndex;

    }
    
}
