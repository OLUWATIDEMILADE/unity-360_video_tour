using UnityEngine;
using UnityEngine.SceneManagement;

public class OutroLoader : MonoBehaviour
{
    public void LoadOutro()
    {
        SceneManager.LoadScene("OutroScene"); // Match your Outro scene name
    }
}
