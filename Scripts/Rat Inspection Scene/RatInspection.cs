
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RatInspection : MonoBehaviour
{
    [Header("Tool")]
    [SerializeField] private ToolManager toolManager;

    [Header("Magnified View")]
    [SerializeField] private GameObject magnifiedViewPanel;
    [SerializeField] private Image magnifiedImage;
    [SerializeField] private Sprite magnifiedSprite;

    [Header("Condition Information")]
    [SerializeField] private GameObject informationPanel;
    [SerializeField] private TMP_Text conditionName;
    [SerializeField] private TMP_Text conditionDescription;
    [SerializeField] private TMP_Text dangerLevel;

    [SerializeField] private string condition;
    [SerializeField] private string description;
    [SerializeField] private string danger;

    private void OnMouseEnter()
    {
        if (!toolManager.IsMagnifyingGlassSelected)
        {
            return;
        }

        // Show the magnified image
        magnifiedImage.sprite = magnifiedSprite;
        magnifiedViewPanel.SetActive(true);

        // Show the condition information
        informationPanel.SetActive(true);
        conditionName.text = condition;
        conditionDescription.text = description;
        dangerLevel.text = "Danger Level: " + danger;
    }

    private void OnMouseExit()
    {
        magnifiedViewPanel.SetActive(false);
        informationPanel.SetActive(false);
    }
}
