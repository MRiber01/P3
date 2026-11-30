using System;
using System.Collections.Generic;
using UnityEngine;

public class UserDataCheckPoint
{
    string clientAngle;
    public void GetUserData (string clientAngle)
    {
        this.clientAngle = clientAngle;
    }
    
    private static string[] SplitData (string clientAngle)
    {
        // The characters which are used for splitting the string
        string[] splitters = {"(", ")", "[", "]", "[(", ")]", " ", ","};
        
        // Count of substrings to be returned
        int subStrings = 2;

        // Splitting the string
        string[] angleString = clientAngle.Split(splitters, subStrings, StringSplitOptions.RemoveEmptyEntries);
        
        return angleString;
    }

    public void AddToList()
    {
        List<string> dataList = new List<string>();
        SplitData(clientAngle);
        
        if (dataList[0] == "kneeAngle:")
        {
            Debug.Log("KNEE YAY" + dataList[1]);
        }
        else if (dataList[0] == "hipAngle:")
            Debug.Log("HIP YES" + dataList[1]);
    }
}
