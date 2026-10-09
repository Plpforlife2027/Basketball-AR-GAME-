using UnityEngine;
using UnityEngine.InputSystem;

public class ShotMeterController : MonoBehaviour
{
    [Header("References")]
    public RectTransform indicator;
    public BasketballController basketball;

    [Header("Meter Settings")]
    public float moveSpeed = 250f;
    public float leftLimit = -160f;
    public float rightLimit = 160f;

    [Header("Green Zone")]
    public float greenLeft = -35f;
    public float greenRight = 35f;

    private bool charging = false;
    private bool movingRight = true;
    private Vector2 startingPosition;

    void Start()
    {
        if (indicator != null)
        {
            startingPosition = indicator.anchoredPosition;
        }
    }

    void Update()
    {
        bool pressedThisFrame = false;
        bool currentlyPressed = false;
        bool releasedThisFrame = false;

        // ANDROID TOUCH
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            pressedThisFrame = touch.press.wasPressedThisFrame;
            currentlyPressed = touch.press.isPressed;
            releasedThisFrame = touch.press.wasReleasedThisFrame;
        }

        // MOUSE - useful for testing in Unity Editor
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                pressedThisFrame = true;

            if (Mouse.current.leftButton.isPressed)
                currentlyPressed = true;

            if (Mouse.current.leftButton.wasReleasedThisFrame)
                releasedThisFrame = true;
        }

        // KEYBOARD - useful for testing in Unity Editor
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                pressedThisFrame = true;

            if (Keyboard.current.spaceKey.isPressed)
                currentlyPressed = true;

            if (Keyboard.current.spaceKey.wasReleasedThisFrame)
                releasedThisFrame = true;
        }

        // START SHOT
        if (pressedThisFrame && !charging)
        {
            charging = true;
            movingRight = true;

            Debug.Log("SHOT METER STARTED!");
        }

        // MOVE METER WHILE HOLDING
        if (charging && currentlyPressed)
        {
            MoveIndicator();
        }

        // RELEASE SHOT
        if (charging && releasedThisFrame)
        {
            charging = false;

            ReleaseShot();
            ResetMeter();
        }
    }

    void MoveIndicator()
    {
        if (indicator == null)
            return;

        float movement = moveSpeed * Time.deltaTime;
        float newX = indicator.anchoredPosition.x;

        if (movingRight)
        {
            newX += movement;

            if (newX >= rightLimit)
            {
                newX = rightLimit;
                movingRight = false;
            }
        }
        else
        {
            newX -= movement;

            if (newX <= leftLimit)
            {
                newX = leftLimit;
                movingRight = true;
            }
        }

        indicator.anchoredPosition =
            new Vector2(newX, indicator.anchoredPosition.y);
    }

    void ReleaseShot()
    {
        if (indicator == null)
            return;

        float x = indicator.anchoredPosition.x;
        float accuracy;

        if (x >= greenLeft && x <= greenRight)
        {
            accuracy = 1f;

            Debug.Log("GREEN RELEASE! Accuracy: " + accuracy);
        }
        else
        {
            accuracy = 0f;

            Debug.Log("SHOT MISSED! NOT IN GREEN ZONE!");
        }

        if (basketball != null)
        {
            basketball.ShootWithMeter(accuracy);
        }
        else
        {
            Debug.LogError(
                "Basketball reference is missing from ShotMeterController!"
            );
        }
    }

    void ResetMeter()
    {
        if (indicator == null)
            return;

        indicator.anchoredPosition = startingPosition;
        movingRight = true;

        Debug.Log("SHOT METER RESET!");
    }
}