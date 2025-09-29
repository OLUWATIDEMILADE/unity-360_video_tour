using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitApp : MonoBehaviour
{
    // Quit app
    public void QuitApp()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // For testing in Unity
#else
            Application.Quit(); // For Quest build
#endif
    }

    // Restart tour (load Welcome scene)
    public void RestartTour()
    {
        SceneManager.LoadScene("WelcomeScene");
    }
}
