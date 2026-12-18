using TMPEffects.CharacterData;
using TMPEffects.Components;
using UnityEngine;

/// <summary>
/// Animal-Crossing-style talking blips while the dialogue typewriter runs.
/// Each speaker gets their own pitch. Added automatically by Sfx to every DialogueUI.
/// </summary>
public class DialogueVoice : MonoBehaviour
{
    private TMPWriter writer;
    private DialogueManager manager;
    private int count;
    private float lastBlip;
    private string speaker = "";

    private void Start()
    {
        writer = GetComponentInChildren<TMPWriter>(true);
        if (writer != null) writer.OnCharacterShown.AddListener(OnCharacter);

        manager = DialogueManager.Instance;
        if (manager != null)
        {
            manager.OnDialogueStarted += OnStarted;
            manager.OnLineChanged += OnLine;
        }
    }

    private void OnDestroy()
    {
        if (writer != null) writer.OnCharacterShown.RemoveListener(OnCharacter);
        if (manager != null)
        {
            manager.OnDialogueStarted -= OnStarted;
            manager.OnLineChanged -= OnLine;
        }
    }

    private void OnStarted(DialogueData data) => Sfx.Play("dialogue_open", 0.6f);

    private void OnLine(string who, string line)
    {
        speaker = who ?? "";
        count = 0;
    }

    private void OnCharacter(TMPWriter w, CharData c)
    {
        // Read the speaker live, in case this voice was added mid-conversation.
        if (manager != null && manager.IsActive() && manager.CurrentDialogue != null)
            speaker = manager.CurrentDialogue.lines[manager.CurrentLineIndex].speaker ?? "";

        if (speaker.Length == 0) return;          // narration lines stay silent
        if (char.IsWhiteSpace(c.info.character) || char.IsPunctuation(c.info.character)) return;
        if (count++ % 2 != 0) return;              // every other letter
        if (Time.unscaledTime - lastBlip < 0.045f) return;
        lastBlip = Time.unscaledTime;
        Sfx.Play("talk_blip", 0.45f, PitchFor(speaker), 0.06f);
    }

    private static float PitchFor(string who)
    {
        switch (who)
        {
            case "Wizard Shrew": return 1.5f;
            case "Mr. Moneybags": return 0.72f;
            case "Player":
            case "Traveller": return 1.05f;
        }
        // Everyone else: a steady pitch picked from their name.
        int h = 0;
        foreach (char ch in who) h = h * 31 + ch;
        return 0.8f + (Mathf.Abs(h) % 50) / 100f;
    }
}
