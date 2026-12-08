using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FBReplayController : MonoBehaviour
{
    private Camera camera;
    private float delayBetweenFrames = 0.01f; 
    public static List<Texture2D> frames = new List<Texture2D>(); 

    private static bool isRecording = false;
    bool isPlaying = false;
    
    private CanvasRenderer imgRenderer;
    private RawImage quadImage;

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Active_Exercise" && camera == null)
            camera = GameObject.FindGameObjectWithTag("RecorderCam").GetComponent<Camera>();
        else if (SceneManager.GetActiveScene().name == "AfterSession" && isPlaying == false)
        {
            if (imgRenderer == null)
            {
                imgRenderer = GameObject.FindGameObjectWithTag("QuadRenderer").GetComponent<CanvasRenderer>();
            }
            startPlayback();
        }
    }

    private void LateUpdate()
    {
        recordFrame();
    }

    public static void startRecording()
    {
        frames.Clear();
        isRecording = true;
        print("Recording started");
    }
    
    public static void stopRecording()
    {
        isRecording = false;
        print("Recording stopped");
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
        imgRenderer.SetTexture(frame);
    }

    public void startPlayback()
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
