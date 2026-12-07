using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionFeedback : MonoBehaviour
{
    public Image smileyPlaceholder;
    Image smiley;
    
    public TMP_Text commentPlaceholder;
    string comment;
    
    void Start()
    {
        smiley = smileyPlaceholder;
        comment = commentPlaceholder.text;
    }

    private Image smileyRating()
    {
        
        
        return smiley;
    }
    
    private string commentRating()
    {
        
        
        return comment;
    }
}
