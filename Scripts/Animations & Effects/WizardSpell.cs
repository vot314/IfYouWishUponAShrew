using UnityEngine;

/// <summary>
/// Switches the Wizard Shrew to his wand-raised "WizardSpell" sprite (used whenever he
/// bends time). Stops anything that would overwrite the sprite, and adds a small magic glow.
/// </summary>
public static class WizardSpell
{
    public static void Cast(GameObject wizard, Sprite spellSprite)
    {
        if (wizard == null || spellSprite == null) return;

        var sr = wizard.GetComponentInChildren<SpriteRenderer>();
        if (sr == null) return;

        var anim = sr.GetComponent<Animator>();
        if (anim != null) anim.enabled = false;

        foreach (var idle in wizard.GetComponentsInChildren<CritterIdle>()) idle.enabled = false;
        foreach (var bob in wizard.GetComponentsInChildren<NpcBob>()) bob.enabled = false;
        sr.sprite = spellSprite;
        Sfx.Play("wish_sparkle", 0.7f, 1.2f);

        // Glowing magic outline (edge only, so his colours stay intact).
        if (sr.GetComponentInChildren<OutlineGlow>() == null)
            OutlineGlow.Add(sr, new Color(0.85f, 0.55f, 1f, 1f));
    }
}
