using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackController : MonoBehaviour
{
    [SerializeField] private float correctionThreshold = 0.2f;
    
    [SerializeField] private RawImage visualFeedbackImage;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Texture[] smileys;

    //score is the score calculated from Scoring.cs, it should be a number between 0-100, the closer to 0 the better
    //kneeDeviation, kneeDeviation and timeDeviation is the comparison from user to ref data, it should be a number close to 1, the closer to 1 the better
    public void GiveVisualFeedback(float score)
    {
        switch (score)
        {
            case <10:
                visualFeedbackImage.texture = smileys[0];
                break;
            case <30:
                visualFeedbackImage.texture = smileys[1];
                break;
            case <50:
                visualFeedbackImage.texture = smileys[2];
                break;
            case <70:
                visualFeedbackImage.texture = smileys[3];
                break;
            case <90:
                visualFeedbackImage.texture = smileys[4];
                break;
        }
    }

    public void GiveCorrectionFeedback(float kneeDeviation, float hipDeviation, float timeDeviation)
    {
        
        switch (FindLargestDeviation(kneeDeviation, hipDeviation, timeDeviation))
        {
            case "knee":
                if (kneeDeviation > 1+ correctionThreshold || kneeDeviation < 1-correctionThreshold)
                {
                    if (kneeDeviation > 1)
                    {
                        feedbackText.text = "Knee too low!";
                    }
                    else
                    {
                        feedbackText.text = "Knee too high!";
                    }
                }
                else
                {
                    feedbackText.text = "";
                }
                break;
            case "hip":
                if (hipDeviation > correctionThreshold)
                {
                    if (hipDeviation > 1)
                    {
                        feedbackText.text = "Lean more forward!";
                    }
                    else
                    {
                        feedbackText.text = "Lean more back!";
                    }
                }
                else
                {
                    feedbackText.text = "";
                }
                break;
            case "time":
                if (timeDeviation > correctionThreshold)
                {
                    if (timeDeviation/2 > 1)
                    {
                        feedbackText.text = "Too slow!";
                    }
                    else
                    {
                        feedbackText.text = "Too fast!"; 
                    }
                }
                else
                {
                    feedbackText.text = "";
                }
                break;
        }
    } 

    private string FindLargestDeviation(float knee, float hip, float time)
    {
        knee = Mathf.Abs(1-knee);
        hip = Mathf.Abs(1-hip);
        time = Mathf.Abs(1-time);

        if (knee > hip)
        {
            if (knee > time)
                return "knee";
            else
                return "time";
        }
        else
        {
            if (hip > time)
                return "hip";
            else
                return "time";
        }
        
    }
    
}
