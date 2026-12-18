
using System.Collections;
using UnityEngine;

public class Rat : MonoBehaviour
{
    [Header("Graphics")]
    [SerializeField] private Sprite rat_good;
    [SerializeField] private Sprite rat_bad;
    [SerializeField] private Sprite rat_good_d;
    [SerializeField] private Sprite rat_bad_d;

    [Header("Game Manager")]
    [SerializeField] private RatGameManager gameManager;

    private SpriteRenderer spriteRenderer;

    private Vector2 hiddenPosition = new Vector2(-2.82f, -2.56f);
    private Vector2 visiblePosition = new Vector2(-2.82f, -1.03f);

    private float showDuration = 0.5f;
    private float duration = 1f;
    private float clickedDuration = 0.5f;

    private bool isVisible = false;
    private bool isClicked = false;
    private bool isBad = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        StartCoroutine(ShowHide());
    }

    private IEnumerator ShowHide()
    {
        while (true)
        {
            isClicked = false;
            isVisible = false;

            // 70% bad rats, 30% good rats.
            isBad = Random.value < 0.7f;

            spriteRenderer.sprite = isBad ? rat_bad : rat_good;

            if (gameManager != null && gameManager.IsGameActive)
                Sfx.Play("rat_pop", 0.25f, 1f, 0.15f);

            // Pop up
            float elapsed = 0f;

            while (elapsed < showDuration)
            {
                transform.localPosition = Vector2.Lerp(
                    hiddenPosition, visiblePosition, elapsed / showDuration);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = visiblePosition;
            isVisible = true;

            // Wait while visible, unless clicked.
            float timer = 0f;

            while (timer < duration && !isClicked)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            isVisible = false;

            bool gameOver = false;

            // Handle click
            if (isClicked)
            {
                if (isBad)
                {
                    // Successful hit on bad rat.
                    spriteRenderer.sprite = rat_bad_d;

                    Sfx.Play("rat_bonk", 0.8f, 1f, 0.08f);
                    Sfx.Play("rat_squeak", 0.6f, 1f, 0.15f);

                    gameManager.RegisterBadRatCaught();
                }
                else
                {
                    // Player clicked a good rat.
                    spriteRenderer.sprite = rat_good_d;

                    Sfx.Play("rat_bonk", 0.7f, 1f, 0.08f);
                    Sfx.Play("good_rat_hurt", 0.7f);

                    gameOver = gameManager.RegisterGoodRatClick();
                }

                yield return new WaitForSeconds(clickedDuration);
            }

            // Pop down
            elapsed = 0f;

            while (elapsed < showDuration)
            {
                transform.localPosition = Vector2.Lerp(
                    visiblePosition, hiddenPosition, elapsed / showDuration);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = hiddenPosition;

            // Freeze the game if the shared counter reached 3.
            if (gameOver)
            {
                gameManager.FreezeGame();
                yield break;
            }

            // Wait before the next rat appears.
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void OnMouseDown()
    {
        if (gameManager == null || !gameManager.IsGameActive)
        {
            return;
        }

        if (isVisible && !isClicked)
        {
            isClicked = true;
        }
    }
}
