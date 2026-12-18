using UnityEngine;

public class NotebookTestAdder : MonoBehaviour
{
    [SerializeField] private NotebookEntry[] entries;
    private GiveItem giveItem;

    void Start()
    {
        giveItem = GetComponent<GiveItem>();

        if (NotebookManager.Instance == null)
        {
            Debug.LogError("NotebookManager.Instance is null. Is NotebookManager on your GameManager object?");
            return;
        }

        foreach (NotebookEntry entry in entries)
            NotebookManager.Instance.AddEntry(entry);

        Debug.Log($"NotebookTestAdder added {entries.Length} entries");

        giveItem.Give();
    }
}