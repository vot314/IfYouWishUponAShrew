using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// When Decision1 is loaded directly from StopShipScene, spawns a wizard sprite and
/// a line of text onto the canvas. Any other entry into Decision1 shows neither.
///
/// Set CameFromStopShip = true before loading Decision1 to enable them.
/// </summary>
public class Decision1WizardIntro : MonoBehaviour
{
    /// <summary>Set by the caller (StopShipScene) before transitioning. Consumed on Awake.</summary>
    public static bool CameFromStopShip = false;

    [SerializeField] private Canvas canvas;
    [SerializeField] private Sprite wizardSprite;

    [Header("Layout (canvas anchored positions)")]
    [SerializeField] private Vector2 wizardPosition = new Vector2(-737f, -382f);
    [SerializeField] private Vector2 textPosition = new Vector2(26f, -382f);
    [SerializeField] private Vector2 wizardSize = new Vector2(300f, 270f);
    [SerializeField] private string messageText = "";

    private void Awake()
    {
        if (!CameFromStopShip)
            return;

        // Consume the flag so a later, normal entry shows nothing.
        CameFromStopShip = false;

        if (canvas == null)
            canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
            return;

        SpawnWizard();
        SpawnText();
    }

    private void SpawnWizard()
    {
        if (wizardSprite == null) return;

        GameObject go = new GameObject("wizard");
        go.transform.SetParent(canvas.transform, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = wizardSize;
        rt.anchoredPosition = wizardPosition;

        Image img = go.AddComponent<Image>();
        img.sprite = wizardSprite;
        img.raycastTarget = false;
        img.SetNativeSize();
        // Keep the requested display size rather than native pixel size.
        rt.sizeDelta = wizardSize;
    }

    private void SpawnText()
    {
        GameObject go = new GameObject("WizardText");
        go.transform.SetParent(canvas.transform, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.sizeDelta = new Vector2(600f, 200f);
        rt.anchoredPosition = textPosition;

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = messageText;
        tmp.fontSize = 36;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.enableWordWrapping = true;
    }
}
