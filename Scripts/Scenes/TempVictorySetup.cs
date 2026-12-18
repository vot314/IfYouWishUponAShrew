using UnityEngine;

/// <summary>
/// On the tempvictory scene load, optionally hides the "Shrews" and/or "Rats" groups.
/// Callers set the matching flag before transitioning so the group is hidden in Awake,
/// before the first frame renders. Flags reset after use so other entry points keep
/// the default (visible).
/// </summary>
public class TempVictorySetup : MonoBehaviour
{
    /// <summary>Set by the caller before loading tempvictory. Consumed on Awake.</summary>
    public static bool HideShrewsOnLoad = false;

    /// <summary>Set by the caller before loading tempvictory. Consumed on Awake.</summary>
    public static bool HideRatsOnLoad = false;

    /// <summary>Set before loading tempvictory when the player fell overboard (StopShipScene):
    /// both groups are hidden and the "washed ashore" ending plays. Consumed on Awake.</summary>
    public static bool DrownedOnLoad = false;

    /// <summary>True for this visit if the player arrived via DrownedOnLoad.</summary>
    public static bool ArrivedDrowned { get; private set; }

    [SerializeField] private GameObject shrews;
    [SerializeField] private GameObject rats;

    private void Awake()
    {
        ArrivedDrowned = DrownedOnLoad;
        if (DrownedOnLoad)
        {
            HideShrewsOnLoad = true;
            HideRatsOnLoad = true;
        }

        if (HideShrewsOnLoad && shrews != null)
            shrews.SetActive(false);

        if (HideRatsOnLoad && rats != null)
            rats.SetActive(false);

        // Reset so a later, normal entry into this scene shows both groups.
        HideShrewsOnLoad = false;
        HideRatsOnLoad = false;
        DrownedOnLoad = false;
    }
}
