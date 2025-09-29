using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ShowInfo : MonoBehaviour
{
    [Header("Assign your info panel here")]
    public GameObject infoPanel;

    private XRBaseInteractable interactable;
    private bool isVisible = false;

    void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null)
        {
            // When player clicks with controller
            interactable.selectEntered.AddListener(_ => ToggleInfo());
        }
    }

    public void ToggleInfo()
    {
        isVisible = !isVisible;
        if (infoPanel != null)
            infoPanel.SetActive(isVisible);
    }
}
