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
        int index = DataLists.hipUserData.Count-1;
        
        //float kneeDeviationScore = DataLists.kneeUserData[index] / DataLists.kneeReferenceData[];
        
        
        
        
    }
    
}
