using UnityEngine;
using UnityEngine.SceneManagement;

public class StartTour : MonoBehaviour
{
    public string sceneToLoad = "MainScene"; // Name of your main walkthrough scene

    public void LoadTour()
    {
        SceneManager.LoadScene(sceneToLoad);
    }
}
