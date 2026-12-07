using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FBReplayController : MonoBehaviour
{
    public Camera camera;
    private float delayBetweenFrames = 0.01f;
    private List<Texture2D> frames = new List<Texture2D>();

    private bool isRecording = false;
    bool isPlaying = false;
    
    public Renderer quadRenderer;
    private RawImage quadImage;

    private void LateUpdate()
    {
        recordFrame();
    }

    void startRecording()
    {
        frames.Clear();
        isRecording = true;
    }
    
    void stopRecording()
    {
        isRecording = false;
    }

    void recordFrame()
    {
        if (isRecording)
        {
            Texture2D frame = captureFrame();
            frames.Add(frame);
        }
    }

    Texture2D captureFrame()
    {
        RenderTexture currRenderTexture = RenderTexture.active;
        RenderTexture.active = camera.targetTexture;
        
        Texture2D frame = new Texture2D(camera.targetTexture.width, camera.targetTexture.height);
        frame.ReadPixels(new Rect(0, 0, camera.targetTexture.width, camera.targetTexture.height), 0, 0);
        frame.Apply();
        
        RenderTexture.active = currRenderTexture;
        return frame;
    }

    void displayFrame(Texture2D frame)
    {
        quadRenderer.material.mainTexture = frame;
    }

    void startPlayback()
    {
        if (!isPlaying && frames.Count > 0)
            StartCoroutine(playBack());
    }

    IEnumerator playBack()
    {
        isPlaying = true;

        for (int i = 0; i < frames.Count; i++)
        {
            displayFrame(frames[i]);
            yield return new WaitForSeconds(delayBetweenFrames);
        }
        
        isPlaying = false;
    }
}
