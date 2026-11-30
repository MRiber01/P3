using System;
using System.Collections.Generic;

public class UserDataCheckPoint
{
    public float GetData(string clientAngle)
    {
        // The characters which are used for splitting the string
        string[] splitters = {"(", ")", "[", "]", "[(", ")]", " ", ","};
        
        // Count of substrings to be returned
        int subStrings = 2;

        // Splitting the string
        string[] angleString = clientAngle.Split(splitters, subStrings, StringSplitOptions.RemoveEmptyEntries);
        float angle = float.Parse(angleString[0]);
        
        return angle;
    }

    
}
