using UnityEngine;

public class BasketballCameraFollow : MonoBehaviour
{
    [Header("References")]
    public Transform basketball;

    [Header("Follow Settings")]
    public float followSpeed = 3f;

    [Header("Horizontal Limits")]
    public float minX = -2f;
    public float maxX = 2f;

    [Header("Depth Limits")]
    public float minZ = -2f;
    public float maxZ = 5f;

    private Vector3 startingPosition;

    void Start()
    {
        startingPosition = transform.position;

        if (basketball == null)
        {
            Debug.LogError("Basketball reference is missing!");
        }
    }

    void LateUpdate()
    {
        if (basketball == null)
            return;

        Vector3 targetPosition = startingPosition;

        // Follow basketball left/right
        targetPosition.x = Mathf.Clamp(
            basketball.position.x,
            startingPosition.x + minX,
            startingPosition.x + maxX
        );

        // Follow basketball forward/backward
        targetPosition.z = Mathf.Clamp(
            basketball.position.z,
            startingPosition.z + minZ,
            startingPosition.z + maxZ
        );

        // Keep Y completely stable
        targetPosition.y = startingPosition.y;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
}