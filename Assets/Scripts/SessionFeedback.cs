using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SessionFeedback : MonoBehaviour
{
    // 5 smileys available
    [SerializeField] private List<Texture2D> possibleSmiley;
    private List<int> smileysCount;
    string mostShownSmiley;
    private Sprite smiley;
    public Image smileyPlaceholder;
    
    // 6 comments available
    [SerializeField] private List<string> possibleComments;
    private List<int> commentCount;
    string mostShownComment;
    private string comment;
    public TMP_Text commentPlaceholder;

    void Start()
    {
        smileysCount = new List<int>{0,0,0,0,0};
        commentCount = new List<int>{0,0,0,0,0,0};
        smileyRating();
        commentRating();
    }

    private void smileyRating()
    {
        int amountShown = 0;
        
        for (int i = 0; i < possibleSmiley.Count; i++)
        {
            for (int j = 0; j < DataLists.smileyScoreData.Count; j++)
            {
                if (possibleSmiley[i].name == DataLists.smileyScoreData[j])
                    smileysCount[i]++;
            }
        }
        
        for (int i = 0; i < smileysCount.Count; i++)
        {
            print("smiley count: " + smileysCount[i]);
            
            if (smileysCount[i] > amountShown)
            {
                amountShown = smileysCount[i];
                mostShownSmiley = possibleSmiley[i].name;
            }
        }

        switch (mostShownSmiley)
        {
            case "Smiley_1":
                smiley = Sprite.Create(possibleSmiley[0], 
                    new Rect(0, 0, possibleSmiley[0].width, possibleSmiley[0].height), 
                    new Vector2(possibleSmiley[0].width/2, possibleSmiley[0].height/2) );
                smileyPlaceholder.sprite = smiley;
                break;
            case "Smiley_2":
                smiley = Sprite.Create(possibleSmiley[1], 
                    new Rect(0, 0, possibleSmiley[1].width, possibleSmiley[1].height), 
                    new Vector2(possibleSmiley[1].width/2, possibleSmiley[1].height/2) );
                smileyPlaceholder.sprite = smiley;
                break;
            case "Smiley_3":
                smiley = Sprite.Create(possibleSmiley[2], 
                    new Rect(0, 0, possibleSmiley[2].width, possibleSmiley[2].height), 
                    new Vector2(possibleSmiley[2].width/2, possibleSmiley[2].height/2) );
                smileyPlaceholder.sprite = smiley;
                break;
            case "Smiley_4":
                smiley = Sprite.Create(possibleSmiley[3], 
                    new Rect(0, 0, possibleSmiley[3].width, possibleSmiley[3].height), 
                    new Vector2(possibleSmiley[3].width/2, possibleSmiley[3].height/2) );
                smileyPlaceholder.sprite = smiley;
                break;
            case "Smiley_5":
                smiley = Sprite.Create(possibleSmiley[4], 
                    new Rect(0, 0, possibleSmiley[4].width, possibleSmiley[4].height), 
                    new Vector2(possibleSmiley[4].width/2, possibleSmiley[4].height/2) );
                smileyPlaceholder.sprite = smiley;
                break;
        }
    }
    
    private void commentRating()
    {
        int amountShown = 0;
        
        for (int i = 0; i < possibleComments.Count; i++)
        {
            for (int j = 0; j < DataLists.commentScoreData.Count; j++)
            {
                if (possibleComments[i] == DataLists.commentScoreData[j])
                    commentCount[i]++;
            }
        }
        
        for (int i = 0; i < commentCount.Count; i++)
        {
            print(possibleComments[i] + " amount: " + commentCount[i]);
            
            if (commentCount[i] > amountShown)
            {
                amountShown = commentCount[i];
                mostShownComment = possibleComments[i];
            }
        }
         
        commentPlaceholder.text = mostShownComment;
    }
}
