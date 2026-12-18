
using System.Collections;
using UnityEngine;

public class MalletClick : MonoBehaviour
{
    [Header("Mallet Sprites")]
    [SerializeField] private SpriteRenderer malletRenderer;
    [SerializeField] private Sprite staticSprite;
    [SerializeField] private Sprite hitSprite;
    [SerializeField] private float hitDuration = 0.1f;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip bangSound;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private float soundVolume = 1f;

    [Header("UI Panels")]
    [SerializeField] private GameObject instructionsPanel;
    [SerializeField] private GameObject timeUpPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    private bool isHitting = false;

    void Start()
    {
        // Disable Animator so it doesn't override sprite changes.
        Animator anim = malletRenderer != null
            ? malletRenderer.GetComponent<Animator>()
            : GetComponent<Animator>();

        if (anim != null)
        {
            anim.enabled = false;
        }

        if (malletRenderer != null && staticSprite != null)
        {
            malletRenderer.sprite = staticSprite;
        }
    }

    void Update()
    {
        // Ignore clicks while any overlay is active.
        if (IsOverlayVisible())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && !isHitting)
        {
            StartCoroutine(DoHit());
        }
    }

    private bool IsOverlayVisible()
    {
        return
            (instructionsPanel != null && instructionsPanel.activeInHierarchy) ||
            (timeUpPanel != null && timeUpPanel.activeInHierarchy) ||
            (gameOverPanel != null && gameOverPanel.activeInHierarchy) ||
            (winPanel != null && winPanel.activeInHierarchy);
    }

    private IEnumerator DoHit()
    {
        isHitting = true;

        // Play mallet sound effect.
        if (audioSource != null && bangSound != null)
        {
            audioSource.PlayOneShot(bangSound, soundVolume);
        }

        // Change mallet sprite.
        malletRenderer.sprite = hitSprite;

        yield return new WaitForSeconds(hitDuration);

        malletRenderer.sprite = staticSprite;

        isHitting = false;
    }
}
