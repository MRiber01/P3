using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackController : MonoBehaviour
{
    [SerializeField] private RawImage visualFeedbackImage;
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private Texture[] smileys;

    public void GiveFeedback(float score, float kneeDeviation, float hipDeviation, float timeDeviation)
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

        switch (FindLargestDeviation(kneeDeviation, hipDeviation, timeDeviation))
        {
            case "knee":
                feedbackText.text = "knæ";
                break;
            case "hip":
                feedbackText.text = "hip";
                break;
            case "time":
                feedbackText.text = "time"; 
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
