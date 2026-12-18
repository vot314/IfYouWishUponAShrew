using TMPro;
using UnityEngine;

/// <summary>
/// ShipScene objective box (same look as the Tutorial's): tells the player who to talk to next,
/// following ShipTalkGate's progress.
/// </summary>
public class ShipObjectives : MonoBehaviour
{
    [SerializeField] private ShipTalkGate gate;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string needBoth = "Talk to the Captain and the Miner.";
    [SerializeField] private string needCaptain = "Talk to the Captain.";
    [SerializeField] private string needMiner = "Talk to the Miner.";
    [SerializeField] private string allDone = "Talk to Mr. Moneybags.";

    private void Update()
    {
        if (gate == null || label == null) return;
        string text = gate.CaptainDone && gate.MinerDone ? allDone
                    : !gate.CaptainDone && !gate.MinerDone ? needBoth
                    : !gate.CaptainDone ? needCaptain : needMiner;
        if (label.text != text) label.text = text;
    }
}
