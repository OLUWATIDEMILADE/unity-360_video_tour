using UnityEngine;

public class NavigateRoom : MonoBehaviour
{
    public GameObject targetRoom;  // Assign the next room root
    public RoomFade fadeController; // Assign fade manager

    // Call this from GazeInteractable when gaze completes
    public void FadeNavigate()
    {
        if (fadeController != null && targetRoom != null)
        {
            fadeController.FadeToRoom(transform.parent.gameObject, targetRoom);
        }
    }
}
