using UnityEngine;

/// <summary>
/// Nameplate colours per character, used by DialogueUI.
/// The name text gets the bright colour; the nameplate backing gets a soft tint of it.
/// Speakers not listed keep the nameplate's original look.
/// </summary>
public static class SpeakerColors
{
    public static bool TryGet(string speaker, out Color color)
    {
        switch (Normalize(speaker))
        {
            case "wizard shrew":
            case "???":           color = Hex("e7a6ff"); return true; // magic purple
            case "mr. moneybags":
            case "mr moneybags":  color = Hex("ffd75e"); return true; // gold
            case "ship captain":
            case "captain":       color = Hex("8fd3ff"); return true; // sea blue
            case "miner":         color = Hex("ffb070"); return true; // dusty orange
            case "player":
            case "traveller":
            case "traveler":      color = Hex("9df2b0"); return true; // the hero's green
            case "ticket master": color = Hex("ff9aa8"); return true;
            case "old guy":
            case "old person":    color = Hex("d9c7a3"); return true;
            case "baker":         color = Hex("ffe0b8"); return true;
            default:              color = Color.white; return false;
        }
    }

    public static bool TryGetPlate(string speaker, out Color plate)
    {
        Color c;
        if (!TryGet(speaker, out c)) { plate = Color.white; return false; }
        // Multiply-tint: mostly white so the plate art still shows, with a hint of the colour.
        plate = Color.Lerp(Color.white, c, 0.55f);
        return true;
    }

    private static string Normalize(string s) => string.IsNullOrEmpty(s) ? "" : s.Trim().ToLowerInvariant();

    private static Color Hex(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }
}
