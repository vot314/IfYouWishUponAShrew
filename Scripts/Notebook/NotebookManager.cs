using System.Collections.Generic;
using UnityEngine;

public class NotebookManager : MonoBehaviour
{
    public static NotebookManager Instance;

    public const int ChapterCount = 3;

    private readonly List<NotebookEntry>[] entries = new List<NotebookEntry>[ChapterCount];
    private readonly bool[] chapterUnlocked = new bool[ChapterCount];

    public event System.Action OnNotebookChanged;

    [SerializeField] private bool unlockByEntries = true;

    void Awake()
    {
        if (Instance != null) {
            Destroy(gameObject); 
            return; 
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < ChapterCount; i++)
            entries[i] = new List<NotebookEntry>();

        chapterUnlocked[0] = true; // chapter 1 is available from the start
    }

    // ---------- Entries ----------

    public void AddEntry(NotebookEntry entry)
    {
        if (entry == null) return;

        List<NotebookEntry> list = entries[(int)entry.chapter];
        if (list.Contains(entry)) return; // no duplicates

        int index = list.Count;
        while (index > 0 && list[index - 1].id > entry.id)
            index--;

        list.Insert(index, entry);
        OnNotebookChanged?.Invoke();
    }

    public void RemoveEntry(NotebookEntry entry)
    {
        if (entry == null) return;

        if (entries[(int)entry.chapter].Remove(entry))
            OnNotebookChanged?.Invoke();
    }

    public bool HasEntry(NotebookEntry entry) =>
        entry != null && entries[(int)entry.chapter].Contains(entry);

    public IReadOnlyList<NotebookEntry> GetEntries(NotebookChapter chapter) =>
        entries[(int)chapter];

    // ---------- Chapter unlocks ----------

    public bool IsChapterUnlocked(NotebookChapter chapter)
    {
        int i = (int)chapter;
        return unlockByEntries ? entries[i].Count > 0 : chapterUnlocked[i];
    }

    public void SetChapterUnlocked(NotebookChapter chapter, bool unlocked)
    {
        if (chapterUnlocked[(int)chapter] == unlocked) return;

        chapterUnlocked[(int)chapter] = unlocked;
        OnNotebookChanged?.Invoke();
    }

    // ---------- Reset (new game) ----------

    public void Clear()
    {
        for (int i = 0; i < ChapterCount; i++)
        {
            entries[i].Clear();
            chapterUnlocked[i] = false;
        }
        chapterUnlocked[0] = true;
        OnNotebookChanged?.Invoke();
    }
}