using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonTextHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform textRectTransform;
    private TextMeshProUGUI tmpText;
    private Vector3 originalPosition;

    [SerializeField] private float hoverYOffset = 1f;
    [SerializeField] private bool boldTextOnHover = true;

    void Start()
    {
        tmpText = GetComponentInChildren<TextMeshProUGUI>();
        if (tmpText != null)
        {
            textRectTransform = tmpText.rectTransform;
            originalPosition = textRectTransform.localPosition;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (textRectTransform != null)
            textRectTransform.localPosition = originalPosition + new Vector3(0, hoverYOffset, 0);

        if (boldTextOnHover && tmpText != null)
            tmpText.fontStyle = FontStyles.Bold;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (textRectTransform != null)
            textRectTransform.localPosition = originalPosition;

        if (boldTextOnHover && tmpText != null)
            tmpText.fontStyle = FontStyles.Normal;
    }
}