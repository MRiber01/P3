using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SplitIntoKoordinates
{
    public List<float> SplitString(string locationStr)
    {
        // The characters which are used for splitting the string
        string[] splitters = {"(", ")", "[", "]", "[(", ")]", " ", ","};
        
        // Count of substrings to be returned
        int subStrings = 9;

        // Splitting the string
        string[] locationList = locationStr.Split(splitters, subStrings, StringSplitOptions.RemoveEmptyEntries);
        List<float> pointsXY = new List<float>();
        
        for (int i = 0; i < locationList.Length; i++)
        {
            string koordinateString = locationList[i];
            //Debug.Log(koordinateString);
            if (koordinateString != "None")
            {
                float koordinateFloat = float.Parse(koordinateString);
                pointsXY.Add(koordinateFloat);
            }
            else
            {
                pointsXY.Add(0);
                pointsXY.Add(0);
            }
        }
        
        Debug.Log(pointsXY);
        return pointsXY;
    }

    /*void AddNReplaceKoorInList (List<float> pointsXY, string koordinateString, int index)
    {
        if (pointsXY.Count < 8)
                    {
                        if (koordinateString != "None")
                        {
                            float koordinateFloat = float.Parse(koordinateString);
                            pointsXY.Add(koordinateFloat);
                        }
                        else
                        {
                            pointsXY.Add(0);
                            pointsXY.Add(0);
                        }
                    }
                    else if (pointsXY.Count > 8)
                    {
                        if (koordinateString != "None")
                        {
                            float koordinateFloat = float.Parse(koordinateString);
                            pointsXY[i] = koordinateFloat;
                        }
                        else
                        {
                            pointsXY[i] = 0;
                            i++;
                            pointsXY[i] = 0;
                        }
                    }
    }*/
}