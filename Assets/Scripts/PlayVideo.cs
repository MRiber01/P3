using UnityEngine;
using UnityEngine.Video;
using UnityEngine.EventSystems;

public class PlayVideo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public VideoPlayer videoPlayer;

    private bool isHovering; // Tracks whether the mouse is hovering over the video player
    private bool firstFrameReady; // Tracks whether the first frame of the video is ready to be displayed


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        videoPlayer.playOnAwake = false; // Disable auto-play on awake
        videoPlayer.isLooping = true; // Enable looping

        videoPlayer.sendFrameReadyEvents = true; // Enable frame ready events
        videoPlayer.prepareCompleted += OnPrepared; // Subscribe to the prepareCompleted event 
        videoPlayer.frameReady += OnFrameReady; // Subscribe to the frameReady event    

        videoPlayer.Prepare(); // Prepare the video for playback
    }

    void OnPrepared(VideoPlayer player)
    {
        // Show the first frame
        player.Play(); // Play the video to display the first frame
    }

    void OnFrameReady(VideoPlayer player, long frameIdx)
    {
        if (!firstFrameReady)
        {
            firstFrameReady = true; // Mark that the first frame is ready
            player.sendFrameReadyEvents = false; // Disable further frame ready events
        
            if (!isHovering)
            {
                player.Pause(); // Pause the video if the mouse is not hovering
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true; // Set hovering state to true
        
        if (firstFrameReady)
        {
            videoPlayer.Play(); // Play the video when the mouse enters
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false; // Set hovering state to false
        
        if (firstFrameReady)
        {
            videoPlayer.Pause(); // Pause the video when the mouse exits
        }
    }

    void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnPrepared; // Unsubscribe from the prepareCompleted event
            videoPlayer.frameReady -= OnFrameReady; // Unsubscribe from the frameReady event
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
