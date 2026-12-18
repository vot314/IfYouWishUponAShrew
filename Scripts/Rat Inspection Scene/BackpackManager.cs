
using UnityEngine;

public class BackpackManager : MonoBehaviour
{
    [SerializeField] private GameObject backpackPanel;

    private void Start()
    {
        backpackPanel.SetActive(false);
    }

    public void ToggleBackpack()
    {
        backpackPanel.SetActive(!backpackPanel.activeSelf);
    }
}
