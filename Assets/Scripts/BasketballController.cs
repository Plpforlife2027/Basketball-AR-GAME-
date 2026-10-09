using UnityEngine;
using System.Collections;

public class BasketballController : MonoBehaviour
{
    [Header("References")]
    public Transform hoopTarget;
    public LeBronCardReaction lebronReaction;
    

    [Header("Held Ball")]
    [Tooltip("Defaults to Main Camera, which is under the XR Origin.")]
    public Transform holdParent;
    public Vector3 heldLocalPosition = new Vector3(0f, -0.35f, 0.75f);
    public Vector3 heldLocalEulerAngles = Vector3.zero;
public LeBronCardsGroup lebronCardsGroup;

    [Header("Shooting")]
    public float shootForce = 17f;
    public float upwardForce = 2f;

    [Header("Green Shot")]
    public bool greenShot = true;
    public float greenFlightTime = 0.8f;

    [Header("Reset")]
    public float resetDelay = 2f;

    [Header("Shot Meter")]
    [Range(0f, 1f)]
    public float shotAccuracy = 0.5f;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip makeSound;
    public AudioClip missSound;

    private Rigidbody rb;

    private Vector3 startingPosition;
    private Quaternion startingRotation;

    private bool hasShot = false;
    private bool madeShot = false;
    private bool basketScored = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("Basketball needs a Rigidbody!");
            return;
        }

        if (hoopTarget == null)
            Debug.LogError("Hoop Target is missing!");

        if (lebronReaction == null)
            Debug.LogError("LeBron Reaction is missing!");

        if (lebronCardsGroup == null)
            Debug.LogError("LeBron Cards Group is missing!");
        if (holdParent == null && Camera.main != null)
            holdParent = Camera.main.transform;

        if (holdParent == null)
        {
            Debug.LogError("Basketball needs a hold parent or a tagged Main Camera!");
            return;
        }

        HoldBall();
    }

    // Called by the Shot Meter
    public void ShootWithMeter(float accuracy)
    {
        if (hasShot)
            return;

        hasShot = true;

        shotAccuracy = accuracy;

        ReleaseBall();


        // Green zone = guaranteed make
        madeShot = shotAccuracy >= 0.45f;

        basketScored = false;

        Debug.Log("SHOT RELEASED! Accuracy: " + shotAccuracy);

        if (madeShot)
        {
            Debug.Log("GREEN RELEASE! GUARANTEED MAKE!");

            ShootGreenBall();

            StartCoroutine(ConfirmGreenMake());
        }
        else
        {
            Debug.Log("SHOT MISSED! NOT IN GREEN ZONE!");

            ShootBallNormally();
        }
    }

    // GREEN SHOT
private void ShootGreenBall()
    {
        if (hoopTarget == null)
        {
            Debug.LogError("Hoop Target is missing!");
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        float flightTime = Mathf.Max(0.1f, greenFlightTime);
        Vector3 displacement = hoopTarget.position - transform.position;
        Vector3 launchVelocity =
            (displacement - 0.5f * Physics.gravity * flightTime * flightTime) /
            flightTime;

        rb.linearVelocity = launchVelocity;

        Debug.Log("GREEN BALL SHOT ON A BALLISTIC PATH TO " + hoopTarget.name + "!");
    }

    // NON-GREEN SHOT
    private void ShootBallNormally()
    {
        if (hoopTarget == null)
        {
            Debug.LogError("Hoop Target is missing!");
            return;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Vector3 direction = hoopTarget.position - transform.position;

        direction.y += upwardForce;

        direction.Normalize();

        rb.AddForce(
            direction * shootForce,
            ForceMode.Impulse
        );

        Debug.Log("Basketball shot toward the hoop!");

        StartCoroutine(AutoReset());
    }

    // Guarantees that a green release counts as a made shot
    private IEnumerator ConfirmGreenMake()
    {
        yield return new WaitForSeconds(greenFlightTime);

        if (!hasShot || !madeShot)
            yield break;

        if (!basketScored)
        {
            basketScored = true;

            Debug.Log("GREEN SHOT CONFIRMED! BASKET MADE!");

            PlayMakeSound();

            HideLeBronCards();
        }

        StartCoroutine(AutoReset());
    }

    // Called by HoopScore
    public void BasketMade()
    {
        if (!hasShot)
            return;

        if (!madeShot)
        {
            Debug.Log(
                "BALL ENTERED HOOP, BUT RELEASE WAS NOT GREEN. MISS!"
            );

            return;
        }

        if (basketScored)
            return;

        basketScored = true;

        Debug.Log("BASKET MADE!");

        PlayMakeSound();

        HideLeBronCards();
    }

    // MAKE SOUND
    private void PlayMakeSound()
    {
        if (audioSource != null && makeSound != null)
        {
            audioSource.PlayOneShot(makeSound);

            Debug.Log("MAKE SOUND PLAYED!");
        }
        else
        {
            Debug.LogWarning("Make sound setup is missing!");
        }
    }

    // MISS SOUND
    private void PlayMissSound()
    {
        if (audioSource != null && missSound != null)
        {
            audioSource.PlayOneShot(missSound);

            Debug.Log("MISS SOUND PLAYED!");
        }
        else
        {
            Debug.LogWarning("Miss sound setup is missing!");
        }
    }

    // SHOW ALL LEBRON CARDS
    private void ShowLeBronCards()
    {
        // Show the original reaction card
        if (lebronReaction != null)
        {
            lebronReaction.ShowReaction();
        }

        // Show all duplicated cards
        if (lebronCardsGroup != null)
        {
            lebronCardsGroup.ShowAllCards();
        }
        else
        {
            Debug.LogError("LEBRON CARDS GROUP REFERENCE IS MISSING!");
        }
    }

    // HIDE ALL LEBRON CARDS
    private void HideLeBronCards()
    {
        // Hide the original reaction card
        if (lebronReaction != null)
        {
            lebronReaction.HideReaction();
        }

        // Hide all duplicated cards
        if (lebronCardsGroup != null)
        {
            lebronCardsGroup.HideAllCards();
        }
        else
        {
            Debug.LogError("LEBRON CARDS GROUP REFERENCE IS MISSING!");
        }
    }

    // RESET TIMER
    private IEnumerator AutoReset()
    {
        yield return new WaitForSeconds(resetDelay);

        ResetBall();
    }

    // RESET BALL
    private void ResetBall()
    {
        // NON-GREEN MISS
        if (!madeShot)
        {
            Debug.Log("RESULT: MISSED SHOT!");

            PlayMissSound();

            ShowLeBronCards();

            Debug.Log("MISSED SHOT → ALL LEBRON CARDS ON!");
        }

        // GREEN SHOT
        else if (basketScored)
        {
            Debug.Log("RESULT: MADE SHOT!");

            HideLeBronCards();
        }

        // SAFETY CASE
        else
        {
            Debug.Log("RESULT: GREEN SHOT DID NOT REGISTER!");

            PlayMissSound();

            ShowLeBronCards();
        }
        HoldBall();

        Debug.Log("Basketball reset!");

        // Ready for another shot
        hasShot = false;
        madeShot = false;
        basketScored = false;
    }

private void ReleaseBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.SetParent(null, true);
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.WakeUp();
    }

    private void HoldBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        transform.SetParent(holdParent, false);
        transform.localPosition = heldLocalPosition;
        transform.localEulerAngles = heldLocalEulerAngles;
    }

}