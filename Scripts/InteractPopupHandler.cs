using UnityEngine;

public class InteractPopupHandler : MonoBehaviour
{
    [SerializeField] private GameObject interactPopup;

    private void Start()
    {
        ToggleIndicator(false);
    }

    public void ToggleIndicator(bool visible) // toggles visibility (true = ON, false = OFF)
    {
        if (interactPopup == null) return;

        interactPopup.SetActive(visible);
    }
}
