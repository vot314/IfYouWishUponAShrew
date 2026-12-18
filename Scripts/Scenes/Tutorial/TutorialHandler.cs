using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class TutorialHandler : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject shipPositionIndicator;
    [SerializeField] private AudioClip shipHorn;
    [SerializeField] private AudioClip bell;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private GameObject UIobjects;
    [SerializeField] private TutorialTimelineHandler timelineHandler;

    [Header("Cameras")]
    [SerializeField] private CinemachineCamera cutsceneCam;
    [SerializeField] private Transform cutsceneTarget;
    [SerializeField] private CinemachineBrain brain;

    [Header("Positions")]
    [SerializeField] private Transform pos1;
    [SerializeField] private Transform pos2;
    [SerializeField] private Transform pos3;
    [SerializeField] private float cameraHeightAboveShip = 2f; // world units

    [Header("Cinematic Bars")]
    [SerializeField] private RectTransform topBar;
    [SerializeField] private RectTransform bottomBar;
    [SerializeField] private float barHeight = 120f;   // in canvas units
    [SerializeField] private float barSlideTime = 0.6f;

    [Header("Timing")]
    [SerializeField] private float cameraToPos1Time = 1.5f;
    [SerializeField] private float shipTravelTime = 4f;
    [SerializeField] private float cameraToPos3Time = 2f;
    [SerializeField] private float pauseAtEnd = 1f;
    [SerializeField] private bool cameraFollowsShip = true;

    private const int ActivePriority = 20;
    private const int InactivePriority = 0;

    void Start()
    {
        SetBars(0f); // make sure bars are hidden at the start

        if (!GameManagerMaster.Instance.completedTutorial)
        {
            GameManagerMaster.Instance.completedTutorial = true;
            StartCoroutine(TutorialSequence());
        }

        else
        {
            timelineHandler.BeginTutorialTimeline();
        }
    }

    private IEnumerator TutorialSequence()
    {
        try
        {
            PlayerControl.Lock();
            UIobjects.SetActive(false);

            yield return new WaitForSeconds(3f);

            // Bars slide in while the camera starts moving (not waited on)
            StartCoroutine(AnimateBars(barHeight, barSlideTime));

            // Start the cutscene cam exactly where the current view is, so the handoff doesn't jump
            cutsceneTarget.position = new Vector3(
                brain.transform.position.x,
                brain.transform.position.y,
                0f);
            cutsceneCam.Priority = ActivePriority;

            // 1. Teleport ship indicator to pos1
            shipPositionIndicator.transform.position = pos1.position;

            // 2. Camera -> pos1
            Vector3 shipCamOffset = cameraFollowsShip ? Vector3.up * cameraHeightAboveShip : Vector3.zero;

            // 3 + 4. Ship pos1 -> pos2, horn plays at the same time

            StartCoroutine(PlayShipBell());

            Transform ship = shipPositionIndicator.transform;
            Vector3 start = pos1.position;
            Vector3 end = pos2.position;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / shipTravelTime;
                ship.position = Vector3.Lerp(start, end, Mathf.Clamp01(t));
                if (cameraFollowsShip)
                    cutsceneTarget.position = ship.position + shipCamOffset;
                yield return null;
            }
            ship.position = end;
            if (cameraFollowsShip)
                cutsceneTarget.position = end + shipCamOffset;

            yield return new WaitForSeconds(0.5f);

            // 5. Camera -> pos3
            yield return MoveTransform(cutsceneTarget, pos3.position, cameraToPos3Time);

            // 6. Bell
            yield return new WaitForSeconds(1f);
            audioSource.PlayOneShot(bell);
            yield return new WaitForSeconds(pauseAtEnd);

            // 7. Back to the player camera, bars slide out at the same time
            Coroutine barsOut = StartCoroutine(AnimateBars(0f, barSlideTime));
            cutsceneCam.Priority = InactivePriority;
            yield return null; // let the Brain register the change
            while (brain.IsBlending)
                yield return null;
            yield return barsOut; // make sure bars are fully gone
        }
        finally
        {
            cutsceneCam.Priority = InactivePriority;
            UIobjects.SetActive(true);
            SetBars(0f); // safety net if the sequence was interrupted
            PlayerControl.Unlock();
            timelineHandler.BeginTutorialTimeline();
        }
    }

    private IEnumerator MoveTransform(Transform target, Vector3 destination, float duration)
    {
        Vector3 from = target.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            // SmoothStep eases in and out
            target.position = Vector3.Lerp(from, destination, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t)));
            yield return null;
        }
        target.position = destination;
    }

    private IEnumerator AnimateBars(float targetHeight, float duration)
    {
        float from = topBar.sizeDelta.y;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            SetBars(Mathf.Lerp(from, targetHeight, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t))));
            yield return null;
        }
        SetBars(targetHeight);
    }

    private IEnumerator PlayShipBell()
    {
        yield return new WaitForSeconds(1f);

        audioSource.PlayOneShot(shipHorn);
    }

    private void SetBars(float height)
    {
        if (topBar != null) topBar.sizeDelta = new Vector2(0f, height);
        if (bottomBar != null) bottomBar.sizeDelta = new Vector2(0f, height);
    }
}