using UnityEngine;

public class RoomButton : MonoBehaviour
{
    public GameObject currentRoom;
    public GameObject nextRoom;
    public GameObject previousRoom;
    public RoomFade fadeController;

    // VR / Button clicks via XR Interaction will still use OnClick in Canvas
    // For editor testing, allow mouse click
    private void OnMouseDown()
    {
        if (nextRoom != null)
            GoNext();
    }

    public void GoNext()
    {
        if (fadeController != null && nextRoom != null)
            fadeController.FadeToRoom(currentRoom, nextRoom);
    }

    public void GoPrevious()
    {
        if (fadeController != null && previousRoom != null)
            fadeController.FadeToRoom(currentRoom, previousRoom);
    }
}
