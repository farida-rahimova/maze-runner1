using UnityEngine;
using Leap;

public class HandGestureController : MonoBehaviour
{
    private Controller leapController; // Leap Motion controller
    public Transform player; // Reference to player Transform

    // Movement parameters
    public float walkSpeed = 1f; // Walking speed
    public float sprintSpeed = 2.5f; // Sprinting speed
    public float sprintThreshold = 0.15f; // Z-axis deviation to trigger sprint
    public float baseRotationSpeed = 300f; // Base rotation speed (increased for faster turning)
    public float zNeutralPoint = -0.18f; // Neutral point for Z-axis movement
    public float neutralZoneRadiusZ = 0.05f; // Z-axis neutral zone
    public float neutralZoneRadiusX = 0.05f; // X-axis neutral zone
    public float rotationAmplifier = 1.5f; // Amplifies rotation responsiveness
    public float zAmplifier = 5f; // Amplifies Z-axis movement
    public float grabThreshold = 0.8f; // Grab strength threshold for detecting grab gestures

    private Hand currentHand; // Store the current detected hand

    void Start()
    {
        leapController = new Controller(); // Initialize Leap Motion controller
    }

    void Update()
    {
        Frame frame = leapController.Frame();

        if (frame.Hands.Count > 0)
        {
            currentHand = frame.Hands[0];
            float handZPosition = currentHand.PalmPosition.z - zNeutralPoint;

            // Forward/Backward movement
            float forwardBackwardSpeed = 0f;
            if (Mathf.Abs(handZPosition) > neutralZoneRadiusZ)
            {
                if (Mathf.Abs(handZPosition) >= sprintThreshold)
                {
                    forwardBackwardSpeed = sprintSpeed * Mathf.Sign(handZPosition);
                }
                else
                {
                    forwardBackwardSpeed = walkSpeed * Mathf.Sign(handZPosition);
                }
            }

            // Rotation
            float rotationSpeed = 0f;
            if (Mathf.Abs(currentHand.PalmPosition.x) > neutralZoneRadiusX)
            {
                float scaledX = Mathf.Abs(currentHand.PalmPosition.x) - neutralZoneRadiusX;
                rotationSpeed = Mathf.Sign(currentHand.PalmPosition.x) * scaledX * baseRotationSpeed * rotationAmplifier;
            }

            // Apply movement and rotation
            CharacterController characterController = player.GetComponent<CharacterController>();
            if (characterController != null)
            {
                Vector3 movement = player.forward * forwardBackwardSpeed * Time.deltaTime;
                characterController.Move(movement);
            }
            else
            {
                Debug.LogError("CharacterController not found on the player!");
            }

            player.Rotate(0, rotationSpeed * Time.deltaTime, 0);
        }
        else
        {
            currentHand = null;
        }
    }

    // Method to check if the hand is grabbing
    public bool IsGrabbing()
    {
        return currentHand != null && currentHand.GrabStrength > grabThreshold;
    }

    // Method to retrieve the current hand (optional, if needed elsewhere)
    public Hand GetCurrentHand()
    {
        return currentHand;
    }
}
