using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UIElements.Image;

public class DataLists : MonoBehaviour
{   
    public static List<float> kneeUserData;
    public static List<float> hipUserData;
    public static List<float> timeUserData;
    
    public static List<float> kneeReferenceData;
    public static List<float> hipReferenceData;
    public static List<float> timeReferenceData;
    
    public static List<string> smileyScoreData;
    public static List<TMP_Text> commentScoreData;
    
    private void Start()
    {
        kneeReferenceData = new List<float> {76.3f, 101.3f, 122.8f, 150.2f, 177.6f, 148.6f, 119.3f, 101f};
        hipReferenceData = new List<float> {109.4f, 101.6f, 102f, 110.9f, 123f, 110.9f, 104.2f,100.6f};
        timeReferenceData = new List<float> {2.6f, 1.17f, 0.36f, 0.44f, 1.23f, 0.9f, 0.3f, 0.47f};
        
        kneeUserData = new List<float> ();
        hipUserData = new List<float> ();
        timeUserData = new List<float> ();
        
        smileyScoreData = new List<string> ();
        commentScoreData = new List<TMP_Text> ();
    }

    public static void AddToList(float data, string thing)
    {
        if (thing == "knee")
        {
            kneeUserData.Add(data);
        }
        else if (thing == "hip")
        {
            hipUserData.Add(data);
        }
        else if (thing == "time")
        {
            timeUserData.Add(data);
        }
    }
    
    public static void AddToScoreList(TMP_Text comment, string smiley)
    {
        commentScoreData.Add(comment);
        smileyScoreData.Add(smiley);
    }

    public void ResetLists()
    {
        kneeUserData.Clear();
        hipUserData.Clear();
        timeUserData.Clear();
    }
}
