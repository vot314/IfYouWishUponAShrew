using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows "You won" / "You lost", plays the matching music, then the Wizard Shrew's line.
/// Works out the ending from which group TempVictorySetup hid on arrival:
/// Rats hidden = the rat hunt was won, Shrews hidden = the player did nothing.
/// If neither is hidden (scene opened directly), it does nothing.
/// </summary>
public class TempVictoryEnding : MonoBehaviour
{
    [Header("Groups (hidden by TempVictorySetup)")]
    [SerializeField] private GameObject shrews;
    [SerializeField] private GameObject rats;

    [Header("Result text")]
    [SerializeField] private TextMeshProUGUI resultText;
    [Tooltip("Optional backing behind the text. Shown and popped instead of the text itself.")]
    [SerializeField] private GameObject resultBanner;
    [SerializeField] private string winText = "YOU WON!";
    [SerializeField] private string loseText = "YOU LOST...";
    [Tooltip("The banner font's '!' is only a small tick; a final '!' is drawn in this font instead.")]
    [SerializeField] private TMP_FontAsset exclamationFont;
    [SerializeField] private Color winColor = new Color(1f, 0.85f, 0.3f);
    [SerializeField] private Color loseColor = new Color(0.85f, 0.25f, 0.25f);

    [Header("Music")]
    [SerializeField] private AudioClip winMusic;
    [SerializeField] private AudioClip loseMusic;
    [SerializeField] private float musicFadeIn = 1f;

    [Header("Ending sound effects (played once, on top of the music)")]
    [SerializeField] private AudioClip shrewEndingSfx;
    [SerializeField] private AudioClip ratEndingSfx;
    [SerializeField, Range(0f, 1f)] private float endingSfxVolume = 0.8f;

    [Header("Dialogue")]
    [SerializeField] private DialogueData winDialogue;
    [SerializeField] private DialogueData loseDialogue;
    [Header("Washed ashore (fell overboard in StopShipScene)")]
    [SerializeField] private string drownedText = "WASHED UP...";
    [SerializeField] private Color drownedColor = new Color(0.55f, 0.8f, 1f);
    [SerializeField] private DialogueData drownedDialogue;

    [Header("Wizard Shrew (appears for the endings that offer a rewind)")]
    [SerializeField] private GameObject wizard;
    [SerializeField] private ParticleSystem wizardPoof;

    [Tooltip("Seconds after the result text appears before the Wizard Shrew speaks.")]
    [SerializeField] private float dialogueDelay = 2.5f;

    private void Start()
    {
        if (resultText != null) resultText.gameObject.SetActive(false);
        if (resultBanner != null) resultBanner.SetActive(false);
        if (wizard != null) wizard.SetActive(false);

        if (TempVictorySetup.ArrivedDrowned)
        {
            StartCoroutine(Run(false, true));
            return;
        }

        bool shrewsGone = shrews != null && !shrews.activeSelf;
        bool ratsGone = rats != null && !rats.activeSelf;
        if (shrewsGone == ratsGone) return; // no ending was chosen: leave the scene as it is

        bool won = ratsGone;
        StartCoroutine(Run(won));
    }

    private IEnumerator Run(bool won, bool drowned = false)
    {
        PlayMusic(won ? winMusic : loseMusic);

        // Let the screen fade in from the transition first.
        yield return new WaitForSeconds(1f);

        if (resultText != null)
        {
            resultText.text = WithBetterExclamation(drowned ? drownedText : won ? winText : loseText);
            resultText.color = drowned ? drownedColor : won ? winColor : loseColor;
            resultText.gameObject.SetActive(true);
            if (resultBanner != null) resultBanner.SetActive(true);
            AudioClip sting = drowned ? null : won ? shrewEndingSfx : ratEndingSfx;
            if (sting != null) AudioSource.PlayClipAtPoint(sting, Camera.main != null ? Camera.main.transform.position : Vector3.zero, endingSfxVolume);
            yield return Pop(resultBanner != null ? resultBanner.transform : resultText.transform);
        }

        yield return new WaitForSeconds(dialogueDelay);

        // The Wizard Shrew pops in the moment he first speaks (and can later rewind time).
        if (wizard != null && DialogueManager.Instance != null)
            DialogueManager.Instance.OnLineChanged += PopInWizardOnFirstLine;

        DialogueData line = drowned ? drownedDialogue : won ? winDialogue : loseDialogue;
        if (line != null && DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(line);
    }

    private string WithBetterExclamation(string text)
    {
        if (exclamationFont == null || string.IsNullOrEmpty(text) || !text.EndsWith("!")) return text;
        MaterialReferenceManager.AddFontAsset(exclamationFont);
        return text.Substring(0, text.Length - 1) + "<font=\"" + exclamationFont.name + "\">!</font>";
    }

    private void PopInWizardOnFirstLine(string speaker, string text)
    {
        if (speaker != "Wizard Shrew" || wizard == null || wizard.activeSelf) return;
        DialogueManager.Instance.OnLineChanged -= PopInWizardOnFirstLine;
        if (wizardPoof != null) Instantiate(wizardPoof, wizard.transform.position, Quaternion.identity).Play();
        Sfx.Play("magic_poof", 0.8f);
        wizard.SetActive(true);
    }

    private void OnDestroy()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.OnLineChanged -= PopInWizardOnFirstLine;
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.FadeIn(clip, musicFadeIn);
            return;
        }

        // No MusicManager (scene opened on its own): play it here instead.
        var source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.Play();
    }

    private static IEnumerator Pop(Transform t)
    {
        // Quick pixel-ish pop: grow past full size, then settle.
        float[] steps = { 0.4f, 0.8f, 1.15f, 1.05f, 1f };
        foreach (float s in steps)
        {
            t.localScale = new Vector3(s, s, 1f);
            yield return new WaitForSeconds(0.05f);
        }
    }
}
