using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NotebookHandler : MonoBehaviour
{
    public static NotebookHandler Instance { get; private set; }

    [SerializeField] private GameObject notebookPanel;
    [SerializeField] private KeyCode toggleKey = KeyCode.Tab;

    [Header("Left page (chapters)")]
    [SerializeField] private Button[] chapterButtons = new Button[3];
    [SerializeField] private Color unlockedColor = Color.white;
    [SerializeField] private Color lockedColor = new Color(0.6f, 0.6f, 0.6f, 1f);
    [SerializeField] private Color unlockedTextColor = Color.white;
    [SerializeField] private Color lockedTextColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    [Header("Right page (entries)")]
    [SerializeField] private Transform entryContainer;
    [SerializeField] private GameObject entryPrefab;
    [SerializeField] private ScrollRect scrollRect;

    [SerializeField] private int entryBottomPadding = 12;

    private bool locked = false;
    public bool IsLocked => locked;

    public bool IsOpen { get; private set; }
    public NotebookChapter SelectedChapter { get; private set; } = NotebookChapter.Chapter1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        notebookPanel.SetActive(false);

        if (NotebookManager.Instance != null)
            NotebookManager.Instance.OnNotebookChanged += OnNotebookChanged;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;

        if (NotebookManager.Instance != null)
            NotebookManager.Instance.OnNotebookChanged -= OnNotebookChanged;
    }

    void Update()
    {
        if (IsOpen && (DialogueManager.Instance.IsActive() || !PlayerControl.InputEnabled))
            Close();

        if (!Input.GetKeyDown(toggleKey)) return;

        if (IsOpen) Close();
        else if (CanOpen()) Open();
    }
    public void Lock()
    {
        locked = true;
        if (IsOpen) Close();
    }

    public void Unlock() => locked = false;
    bool CanOpen()
    {
        return !locked && !DialogueManager.Instance.IsActive() && PlayerControl.InputEnabled;
    }

    void Open()
    {
        IsOpen = true;
        notebookPanel.SetActive(true);
        BuildEntries(true);
    }

    void Close()
    {
        IsOpen = false;
        notebookPanel.GetComponent<UIFadeIn>().FadeOut();
    }

    public void CallOpen()
    {
        if (CanOpen()) Open();
    }

    public void CallClose()
    {
        Close();
    }

    public void Toggle()
    {
        if (IsOpen) CallClose();

        else CallOpen();
    }

    // Hook this up to chapter buttons: OnClick -> NotebookHandler.SelectChapter, with 0, 1 or 2
    public void SelectChapter(int chapterIndex)
    {
        if (chapterIndex < 0 || chapterIndex >= NotebookManager.ChapterCount) return;

        NotebookChapter chapter = (NotebookChapter)chapterIndex;
        NotebookManager manager = NotebookManager.Instance;
        if (manager == null || !manager.IsChapterUnlocked(chapter)) return; // locked chapters can't be opened

        SelectedChapter = chapter;
        if (IsOpen) BuildEntries(true);
    }

    void RefreshChapterButtons()
    {
        NotebookManager manager = NotebookManager.Instance;
        if (manager == null) return;

        for (int i = 0; i < chapterButtons.Length && i < NotebookManager.ChapterCount; i++)
        {
            if (chapterButtons[i] == null) continue;

            bool unlocked = manager.IsChapterUnlocked((NotebookChapter)i);
            chapterButtons[i].image.color = unlocked ? unlockedColor : lockedColor;

            TextMeshProUGUI label = chapterButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.color = unlocked ? unlockedTextColor : lockedTextColor;
        }
    }

    // Only rebuild while open. If closed, Open() rebuilds anyway.
    void OnNotebookChanged()
    {
        if (IsOpen) BuildEntries(false);
    }

    void BuildEntries(bool resetScroll)
    {
        NotebookManager manager = NotebookManager.Instance;
        if (manager == null) return;

        RefreshChapterButtons();

        // safety net: fall back if the selected chapter isn't available
        if (!manager.IsChapterUnlocked(SelectedChapter))
            SelectedChapter = NotebookChapter.Chapter1;

        ClearChildren(entryContainer);

        foreach (NotebookEntry entry in manager.GetEntries(SelectedChapter))
        {
            GameObject page = Instantiate(entryPrefab, entryContainer);
            VerticalLayoutGroup layout = page.GetComponent<VerticalLayoutGroup>();

            if (layout != null)
            {
                RectOffset p = layout.padding;
                layout.padding = new RectOffset(p.left, p.right, p.top, entryBottomPadding);
            }

            TextMeshProUGUI text = page.GetComponentInChildren<TextMeshProUGUI>();

            if (entry.title != "")
            {
                text.text = $"<b>{entry.title}</b>\n{entry.description}";
            }

            else 
            {
                text.text = entry.description;
            }

            text.ForceMeshUpdate();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)entryContainer);

        if (resetScroll && scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 1f;
        }
    }

    static void ClearChildren(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            GameObject child = parent.GetChild(i).gameObject;
            child.SetActive(false); // Destroy is deferred, so hide now to keep the layout correct this frame
            Destroy(child);
        }
    }
}