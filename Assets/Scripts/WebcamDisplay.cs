using UnityEngine;
using UnityEngine.iOS;
using UnityEngine.UI;

public class WebcamDisplay : MonoBehaviour
{
 public RawImage rawImage;
 public Texture CameraTexture;
 WebCamTexture webcamTexture;


 void Start()
 {
    WebCamDevice[] devices = WebCamTexture.devices;
    if (devices.Length > 0)
    {
        Debug.Log("Webcam found: " + devices[0].name);
    }
    else
    {
        Debug.Log("No webcam found.");
    }

    int index = Mathf.Clamp(0, 0, devices.Length - 1);


    webcamTexture = new WebCamTexture(devices[index].name, 1280, 720, 30);
    rawImage.texture = webcamTexture;
    webcamTexture.Play();
 }

 void OnDisable()
    {

    if (webcamTexture != null)
    {
        Debug.Log("Webcam exists");
        Debug.Log("Is playing: " + webcamTexture.isPlaying);

        webcamTexture.Stop();
        Destroy(webcamTexture);
        webcamTexture = null;

        Debug.Log("Webcam stopped.");
    }
    else
    {
        Debug.Log("Webcam texture is null");
    }  
    }


}


