using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RoomFade : MonoBehaviour
{
    public Image fadePanel;   // Assign a full-screen UI Image (black)
    public float fadeDuration = 1f;

    private void Awake()
    {
        if (fadePanel != null)
        {
            Color c = fadePanel.color;
            c.a = 0;
            fadePanel.color = c;
            fadePanel.gameObject.SetActive(true);
        }
    }

    public void FadeToRoom(GameObject currentRoom, GameObject targetRoom)
    {
        StartCoroutine(FadeRoutine(currentRoom, targetRoom));
    }

    private IEnumerator FadeRoutine(GameObject currentRoom, GameObject targetRoom)
    {
        // Fade to black
        float timer = 0f;
        Color c = fadePanel.color;
        while (timer < fadeDuration)
        {
            c.a = Mathf.Lerp(0, 1, timer / fadeDuration);
            fadePanel.color = c;
            timer += Time.deltaTime;
            yield return null;
        }
        c.a = 1;
        fadePanel.color = c;

        // Switch rooms
        if (currentRoom != null) currentRoom.SetActive(false);
        if (targetRoom != null) targetRoom.SetActive(true);

        // Fade back in
        timer = 0f;
        while (timer < fadeDuration)
        {
            c.a = Mathf.Lerp(1, 0, timer / fadeDuration);
            fadePanel.color = c;
            timer += Time.deltaTime;
            yield return null;
        }
        c.a = 0;
        fadePanel.color = c;
    }
}
