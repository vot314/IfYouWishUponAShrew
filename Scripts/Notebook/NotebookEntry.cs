using UnityEngine;

public enum NotebookChapter
{
    Chapter1 = 0,
    Chapter2 = 1,
    Chapter3 = 2
}

[CreateAssetMenu(fileName = "NotebookEntry", menuName = "Game/Notebook Entry")]
public class NotebookEntry : ScriptableObject
{
    public NotebookChapter chapter;
    public int id;
    public string title;
    [TextArea(3, 8)]
    public string description;
}