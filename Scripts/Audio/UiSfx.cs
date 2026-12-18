using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hover and click sounds for a UI button. Added automatically by Sfx at runtime,
/// so nothing in the scenes needs changing. Dialogue choice buttons get the
/// brighter "select" sound instead of the plain click.
/// </summary>
public class UiSfx : MonoBehaviour, IPointerEnterHandler, ISelectHandler
{
    private Selectable selectable;
    private bool isChoice;
    private float lastHover = -1f;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
        isChoice = GetComponentInParent<DialogueUI>() != null;

        if (selectable is Button button)
            button.onClick.AddListener(OnClick);
        else if (selectable is Toggle toggle)
            toggle.onValueChanged.AddListener(_ => OnClick());
    }

    private bool Usable => selectable != null && selectable.IsInteractable();

    public void OnPointerEnter(PointerEventData eventData) => Hover();

    // Keyboard/controller selection moving between buttons.
    public void OnSelect(BaseEventData eventData)
    {
        if (eventData is PointerEventData) return;
        Hover();
    }

    private void Hover()
    {
        if (!Usable) return;
        if (Time.unscaledTime - lastHover < 0.08f) return;
        lastHover = Time.unscaledTime;
        Sfx.Play("ui_hover", 0.6f, 1f, 0.03f);
    }

    private void OnClick()
    {
        Sfx.Play(isChoice ? "ui_select" : "ui_click", 0.8f);
    }
}
