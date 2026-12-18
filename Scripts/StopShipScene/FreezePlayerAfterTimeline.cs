using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// When the given PlayableDirector finishes, pins the player at the exact position
/// the timeline left it in and makes it immovable for the rest of the scene.
/// The movement script, physics and input are all disabled so nothing can shift it.
/// </summary>
public class FreezePlayerAfterTimeline : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField] private GameObject player;

    private bool frozen;

    private void OnEnable()
    {
        if (director != null)
            director.stopped += OnDirectorStopped;
    }

    private void OnDisable()
    {
        if (director != null)
            director.stopped -= OnDirectorStopped;
    }

    private void OnDirectorStopped(PlayableDirector pd)
    {
        if (pd != director) return;
        FreezePlayer();
    }

    private void FreezePlayer()
    {
        if (frozen || player == null) return;
        frozen = true;

        // Capture the exact spot the timeline left the player in.
        Vector3 pinned = player.transform.position;

        // Disable the movement script so it can't read input and drive the body.
        PlayerMovement2D movement = player.GetComponent<PlayerMovement2D>();
        if (movement != null) movement.enabled = false;

        // Disable the Animator so it doesn't animate the transform anymore.
        Animator animator = player.GetComponent<Animator>();
        if (animator != null) animator.enabled = false;

        // Freeze the physics body in place.
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.bodyType = RigidbodyType2D.Static;
        }

        // Keep input locked for the rest of the scene so nothing re-enables movement.
        PlayerControl.Lock();

        // Make sure the transform sits exactly where the timeline ended.
        player.transform.position = pinned;
    }
}
