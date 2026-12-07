using UnityEngine;

public class Exit_System : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Exits the application when the exit button is clicked
    public void exitOnClick()
    {
        Application.Quit();
        Debug.Log("Application has exited.");
    }

    // Changes the scene to the specified scene name
    public void changeScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName); 
    }
    
    // Update is called once per frame
    void Update()
    {
        // Closes the application when the escape key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
            Debug.Log("Escape key pressed. Exiting application.");
        }
    }
}
