using UnityEngine;
using DG.Tweening;

public class MenuPanelUI : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    [Header("Transition Speeds")]
    [SerializeField] private float panelAnimationDuration = 0.75f;
    [SerializeField] private float buttonDropDuration = 0.35f;

    [Header("Button Cascade Settings")]
    [SerializeField] private CanvasGroup[] menuButtons;
    [SerializeField] private float buttonDropDistance = 100f;
    [SerializeField] private float cascadeDelay = 0.1f;
    [SerializeField] private float panelDropDistance = 600f;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        rectTransform.anchoredPosition = new Vector2(0, panelDropDistance);

        foreach (CanvasGroup btnGroup in menuButtons)
        {
            if (btnGroup == null) continue;

            btnGroup.alpha = 0f;
            RectTransform btnRect = btnGroup.GetComponent<RectTransform>();

            btnGroup.DOKill();
            btnRect.DOKill();

            btnRect.anchoredPosition += new Vector2(0, buttonDropDistance);
        }

        canvasGroup.DOKill();
        rectTransform.DOKill();

        // 3. Build the core sequence layout
        Sequence introSequence = DOTween.Sequence();

        introSequence.Append(canvasGroup.DOFade(1f, panelAnimationDuration * 0.8f));
        introSequence.Join(rectTransform.DOAnchorPos(Vector2.zero, panelAnimationDuration).SetEase(Ease.OutCubic));

        for (int i = 0; i < menuButtons.Length; i++)
        {
            CanvasGroup btnGroup = menuButtons[i];
            if (btnGroup == null) continue;

            RectTransform btnRect = btnGroup.GetComponent<RectTransform>();
            Vector2 targetPos = btnRect.anchoredPosition - new Vector2(0, buttonDropDistance);

            float startDelay = (panelAnimationDuration * 0.4f) + (i * cascadeDelay);
            introSequence.Insert(startDelay, btnGroup.DOFade(1f, buttonDropDuration * 0.8f));
            introSequence.Insert(startDelay, btnRect.DOAnchorPos(targetPos, buttonDropDuration).SetEase(Ease.OutSine));
        }

        introSequence.OnComplete(() =>
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        });
    }

    public void ClosePanel(System.Action onCompleteAction)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        canvasGroup.DOFade(0f, panelAnimationDuration * 0.6f);
        rectTransform.DOAnchorPos(new Vector2(0, panelDropDistance), panelAnimationDuration * 0.7f)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                onCompleteAction?.Invoke();
                gameObject.SetActive(false);
            });
    }
}