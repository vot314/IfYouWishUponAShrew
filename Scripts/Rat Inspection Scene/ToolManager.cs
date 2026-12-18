
using UnityEngine;

public class ToolManager : MonoBehaviour
{
    [SerializeField] private GameObject backpackPanel;
    [SerializeField] private Texture2D magnifyingGlassCursor;

    public bool IsMagnifyingGlassSelected { get; private set; }

    public void SelectMagnifyingGlass()
    {
        if (IsMagnifyingGlassSelected)
        {
            // Deselect the magnifying glass
            IsMagnifyingGlassSelected = false;

            // Restore the normal cursor
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        }
        else
        {
            // Select the magnifying glass
            IsMagnifyingGlassSelected = true;

            // Change the cursor
            Cursor.SetCursor(
                magnifyingGlassCursor,
                new Vector2(180, 180),
                CursorMode.Auto
            );
        }
    }
}
