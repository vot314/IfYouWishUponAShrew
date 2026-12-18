using UnityEngine;

/// <summary>
/// Picks which main menu backdrop is shown. Each option is a child of this
/// object (named after the option); the original forest is the scene's
/// "Background" object, which is only switched on/off, never changed.
/// Change "Choice" in the Inspector (works in play mode too) to compare them.
/// To remove the new backdrops entirely: pick ForestOriginal, then delete this object.
/// </summary>
[ExecuteAlways]
public class MenuBackgroundSwitcher : MonoBehaviour
{
    public enum Backdrop { ForestOriginal, HarbourAtDusk, ShipAtSea, IslandBeach }

    [SerializeField] private Backdrop choice = Backdrop.HarbourAtDusk;
    [Tooltip("The original forest background (left untouched apart from being shown or hidden).")]
    [SerializeField] private GameObject forest;
    [SerializeField] private GameObject harbourAtDusk;
    [SerializeField] private GameObject shipAtSea;
    [SerializeField] private GameObject islandBeach;

    public Backdrop Choice
    {
        get => choice;
        set { choice = value; Apply(); }
    }

    private readonly bool[] wasActive = new bool[4];

    private void OnEnable()
    {
        Apply();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.hierarchyChanged += CheckToggles;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.hierarchyChanged -= CheckToggles;
#endif
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        // Unity doesn't allow SetActive inside OnValidate; do it right after.
        UnityEditor.EditorApplication.delayCall += () => { if (this != null) Apply(); };
#endif
    }

    // Ticking a backdrop's checkbox in the Hierarchy also picks it,
    // so the choice and what's on screen can't disagree.
    private void Update() => CheckToggles();

    private void CheckToggles()
    {
        if (this == null) return;
        var options = Options();
        for (int i = 0; i < options.Length; i++)
        {
            bool on = options[i] != null && options[i].activeSelf;
            if (on && !wasActive[i] && i != (int)choice)
            {
                choice = (Backdrop)i;
                Apply();
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    UnityEditor.EditorUtility.SetDirty(this);
                    UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
                }
#endif
                return;
            }
        }
        Remember();
    }

    private GameObject[] Options() => new[] { forest, harbourAtDusk, shipAtSea, islandBeach };

    private void Remember()
    {
        var options = Options();
        for (int i = 0; i < options.Length; i++) wasActive[i] = options[i] != null && options[i].activeSelf;
    }

    private void Apply()
    {
        Show(forest, choice == Backdrop.ForestOriginal);
        Show(harbourAtDusk, choice == Backdrop.HarbourAtDusk);
        Show(shipAtSea, choice == Backdrop.ShipAtSea);
        Show(islandBeach, choice == Backdrop.IslandBeach);
        Remember();
    }

    private static void Show(GameObject go, bool on)
    {
        if (go != null && go.activeSelf != on) go.SetActive(on);
    }
}
