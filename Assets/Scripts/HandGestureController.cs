
// using UnityEngine;
// using Leap;

// public class HandGestureController : MonoBehaviour
// {
//     private Controller leapController; // Leap Motion controller
//     public Transform player; // Reference to player Transform

//     // Movement parameters
//     public float maxSpeed = 5f; // Max walk speed
//     public float sprintSpeed = 8f; // Max sprint speed
//     public float baseRotationSpeed = 75f; // Base rotation speed
//     public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral hand position (z closer to user)
//     public float neutralZoneRadius = 0.08f; // Reduced neutral zone by 10%
//     public float rotationThreshold = 0.1f; // Reduced rotation threshold
//     public float jumpThreshold = 0.125f; // Lowered jump threshold
//     public float jumpForce = 300f; // Force applied for jumping
//     public float grabThreshold = 0.8f; // Grab strength threshold for grabbing

//     private bool isJumping = false; // Track jumping state

//     void Start()
//     {
//         leapController = new Controller(); // Initialize Leap Motion controller
//     }

//     void Update()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Calculate hand position relative to the neutral position
//             Vector3 handRelativePosition = new Vector3(
//                 firstHand.PalmPosition.x - neutralPosition.x,
//                 firstHand.PalmPosition.y - neutralPosition.y,
//                 firstHand.PalmPosition.z - neutralPosition.z
//             );

//             // Debugging: Display hand-relative position
//             Debug.Log($"Hand Position: {handRelativePosition}");

//             // Adjust neutral zone for forward/backward movement (z-axis)
//             float forwardBackwardSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadius)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(
//                     (handRelativePosition.z - Mathf.Sign(handRelativePosition.z) * neutralZoneRadius) / (1 - neutralZoneRadius),
//                     -1f, 1f
//                 ) * (handRelativePosition.z > 0 ? maxSpeed : -maxSpeed);
//             }

//             // Apply sprint scaling
//             if (Mathf.Abs(forwardBackwardSpeed) > maxSpeed * 0.8f)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(forwardBackwardSpeed, -sprintSpeed, sprintSpeed);
//             }

//             // Calculate dynamic rotation speed based on x-axis movement intensity
//             float rotationSpeed = baseRotationSpeed * Mathf.Clamp(Mathf.Abs(handRelativePosition.x) / (1 - rotationThreshold), 1f, 2f);

//             // Calculate rotation (x-axis)
//             float rotation = 0f;
//             if (Mathf.Abs(handRelativePosition.x) > rotationThreshold)
//             {
//                 rotation = Mathf.Sign(handRelativePosition.x) * rotationSpeed * Time.deltaTime;
//             }

//             // Apply movement and rotation
//             player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
//             player.Rotate(0, rotation, 0);

//             // Jump detection (y-axis)
//             if (!isJumping && handRelativePosition.y > jumpThreshold)
//             {
//                 isJumping = true;
//                 Debug.Log("Jump detected!");
//                 Rigidbody rb = player.GetComponent<Rigidbody>();
//                 if (rb != null)
//                 {
//                     rb.AddForce(Vector3.up * jumpForce); // Apply upward force for jump
//                 }
//             }
//             else if (isJumping && handRelativePosition.y <= jumpThreshold)
//             {
//                 isJumping = false;
//                 Debug.Log("Landed!");
//             }

//             // Grab detection
//             if (firstHand.GrabStrength > grabThreshold)
//             {
//                 Debug.Log("Grab detected!");
//                 // Add grab logic
//             }
//         }
//         else
//         {
//             Debug.Log("No hands detected.");
//         }
//     }
// }



// using UnityEngine;
// using Leap;

// public class HandGestureController : MonoBehaviour
// {
//     private Controller leapController; // Leap Motion controller
//     public Transform player; // Reference to player Transform

//     // Movement parameters
//     public float maxSpeed = 5f; // Max walk speed
//     public float sprintSpeed = 8f; // Max sprint speed
//     public float baseRotationSpeed = 75f; // Base rotation speed
//     public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral position
//     public float zAmplifier = 2f; // Amplifies z-axis movement
//     public float neutralZoneRadiusZ = 0.08f; // Neutral zone for z-axis movement
//     public float neutralZoneRadiusX = 0.05f; // Smaller neutral zone for x-axis rotation
//     public float rotationLockThreshold = 0.03f; // Lock rotation to x-axis position
//     public float jumpThreshold = 0.125f; // Jump threshold
//     public float jumpForce = 300f; // Jump force
//     public float grabThreshold = 0.8f; // Grab strength threshold

//     private bool isJumping = false; // Track jumping state

//     void Start()
//     {
//         leapController = new Controller(); // Initialize Leap Motion controller
//     }

//     void Update()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Calculate hand position relative to the neutral position
//             Vector3 handRelativePosition = new Vector3(
//                 firstHand.PalmPosition.x - neutralPosition.x,
//                 firstHand.PalmPosition.y - neutralPosition.y,
//                 firstHand.PalmPosition.z - neutralPosition.z
//             );

//             // Debugging: Display hand-relative position
//             Debug.Log($"Hand Position: {handRelativePosition}");

//             // Adjust forward/backward movement (z-axis)
//             float forwardBackwardSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(
//                     (handRelativePosition.z * zAmplifier - Mathf.Sign(handRelativePosition.z) * neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
//                     -1f, 1f
//                 ) * (handRelativePosition.z > 0 ? maxSpeed : -maxSpeed);
//             }

//             // Apply sprint scaling
//             if (Mathf.Abs(forwardBackwardSpeed) > maxSpeed * 0.8f)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(forwardBackwardSpeed, -sprintSpeed, sprintSpeed);
//             }

//             // Adjust rotation based on x-axis position (lock rotation)
//             float rotationSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.x) > neutralZoneRadiusX)
//             {
//                 rotationSpeed = Mathf.Sign(handRelativePosition.x) * Mathf.Clamp(
//                     Mathf.Abs(handRelativePosition.x) - neutralZoneRadiusX, 0f, 1f
//                 ) * baseRotationSpeed;
//             }

//             // Apply movement and rotation
//             player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
//             player.Rotate(0, rotationSpeed * Time.deltaTime, 0);

//             // Jump detection (y-axis)
//             if (!isJumping && handRelativePosition.y > jumpThreshold)
//             {
//                 isJumping = true;
//                 Debug.Log("Jump detected!");
//                 Rigidbody rb = player.GetComponent<Rigidbody>();
//                 if (rb != null)
//                 {
//                     rb.AddForce(Vector3.up * jumpForce); // Apply upward force for jump
//                 }
//             }
//             else if (isJumping && handRelativePosition.y <= jumpThreshold)
//             {
//                 isJumping = false;
//                 Debug.Log("Landed!");
//             }

//             // Grab detection
//             if (firstHand.GrabStrength > grabThreshold)
//             {
//                 Debug.Log("Grab detected!");
//                 // Add grab logic
//             }
//         }
//         else
//         {
//             Debug.Log("No hands detected.");
//         }
//     }
// }


// using UnityEngine;
// using Leap;

// public class HandGestureController : MonoBehaviour
// {
//     private Controller leapController; // Leap Motion controller
//     public Transform player; // Reference to player Transform

//     // Movement parameters
//     public float maxSpeed = 5f; // Max walk speed
//     public float sprintSpeed = 8f; // Max sprint speed
//     public float baseRotationSpeed = 147f; // Increased rotation speed (40% more)
//     public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral position
//     public float zAmplifier = 4f; // Amplifies z-axis movement
//     public float neutralZoneRadiusZ = 0.08448f; // Reduced by 20% (original * 0.8)

//     public float neutralZoneRadiusX = 0.05f; // Neutral zone for x-axis rotation
//     public float rotationLockThreshold = 0.03f; // Lock rotation to x-axis position
//     public float jumpThreshold = 0.125f; // Jump threshold
//     public float jumpForce = 300f; // Jump force
//     public float grabThreshold = 0.8f; // Grab strength threshold for grabbing

//     private bool isJumping = false; // Track jumping state

//     void Start()
//     {
//         leapController = new Controller(); // Initialize Leap Motion controller
//     }

//     void Update()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Calculate hand position relative to the neutral position
//             Vector3 handRelativePosition = new Vector3(
//                 firstHand.PalmPosition.x - neutralPosition.x,
//                 firstHand.PalmPosition.y - neutralPosition.y,
//                 firstHand.PalmPosition.z - neutralPosition.z
//             );

//             // Debugging: Display hand-relative position
//             Debug.Log($"Hand Position: {handRelativePosition}");

//             // // Adjust forward/backward movement (z-axis)
//             // float forwardBackwardSpeed = 0f;
//             // if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
//             // {
//             //     forwardBackwardSpeed = Mathf.Clamp(
//             //         (handRelativePosition.z * zAmplifier - Mathf.Sign(handRelativePosition.z) * neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
//             //         -1f, 1f
//             //     ) * (handRelativePosition.z > 0 ? maxSpeed : -maxSpeed);
//             // }

//             // // Apply sprint scaling
//             // if (Mathf.Abs(forwardBackwardSpeed) > maxSpeed * 0.8f)
//             // {
//             //     forwardBackwardSpeed = Mathf.Clamp(forwardBackwardSpeed, -sprintSpeed, sprintSpeed);
//             // }

//             // Adjust forward/backward movement (z-axis)
//             float forwardBackwardSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(
//                     (Mathf.Abs(handRelativePosition.z) - neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
//                     0f, 1f
//                 ) * zAmplifier * (handRelativePosition.z > 0 ? 1f : -1f) * maxSpeed;
//             }


//             // Adjust rotation based on x-axis position (lock rotation)
//             // Adjust rotation based on x-axis position (direct scaling to hand position)
//             float rotationSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.x) > neutralZoneRadiusX)
//             {
//                 float distanceFromNeutral = Mathf.Abs(handRelativePosition.x) - neutralZoneRadiusX;
//                 float rotationMultiplier = 4f; // Amplifies rotation responsiveness
//                 rotationSpeed = Mathf.Sign(handRelativePosition.x) * distanceFromNeutral * baseRotationSpeed * rotationMultiplier;
//             }


//             // Apply movement and rotation
//             //player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
//             CharacterController characterController = player.GetComponent<CharacterController>();

//             if (characterController != null)
//             {
//                 Vector3 movement = player.forward * forwardBackwardSpeed * Time.deltaTime;
//                 characterController.Move(movement);
//             }
//             else
//             {
//                 Debug.LogError("CharacterController not found on the player!");
//             }

//             player.Rotate(0, rotationSpeed * Time.deltaTime, 0);

//             // Jump detection (y-axis)
//             // Jump detection (y-axis)
//             if (!isJumping && handRelativePosition.y > jumpThreshold)
//             {
//                 isJumping = true;
//                 Debug.Log("Jump detected!");
//                 Rigidbody rb = player.GetComponent<Rigidbody>();
//                 if (rb != null)
//                 {
//                     rb.velocity = new Vector3(rb.velocity.x, Mathf.Sqrt(2 * jumpForce * Physics.gravity.magnitude), rb.velocity.z);
//                 }
//             }
//             else if (isJumping && handRelativePosition.y <= jumpThreshold)
//             {
//                 isJumping = false;
//                 Debug.Log("Landed!");
//             }


//             // Grab detection
//             if (firstHand.GrabStrength > grabThreshold)
//             {
//                 Debug.Log("Grab detected!");
//                 // Add grab logic
//             }
//         }
//         else
//         {
//             Debug.Log("No hands detected.");
//         }
//     }
// }



// using UnityEngine;
// using Leap;

// public class HandGestureController : MonoBehaviour
// {
//     private Controller leapController; // Leap Motion controller
//     public Transform player; // Reference to player Transform

//     // Movement parameters
//     public float maxSpeed = 5f; // Max walk speed
//     public float sprintSpeed = 8f; // Max sprint speed
//     public float baseRotationSpeed = 147f; // Increased rotation speed
//     public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral position
//     public float zAmplifier = 4f; // Amplifies z-axis movement
//     public float neutralZoneRadiusZ = 0.08448f; // Reduced by 20% (original * 0.8)
//     public float neutralZoneRadiusX = 0.05f; // Neutral zone for x-axis rotation
//     public float rotationLockThreshold = 0.03f; // Lock rotation to x-axis position
//     public float jumpThreshold = 0.125f; // Jump threshold
//     public float jumpForce = 300f; // Jump force
//     public float grabThreshold = 0.8f; // Grab strength threshold for grabbing

//     private bool isJumping = false; // Track jumping state

//     void Start()
//     {
//         leapController = new Controller(); // Initialize Leap Motion controller
//     }

//     void Update()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Calculate hand position relative to the neutral position
//             Vector3 handRelativePosition = new Vector3(
//                 firstHand.PalmPosition.x - neutralPosition.x,
//                 firstHand.PalmPosition.y - neutralPosition.y,
//                 firstHand.PalmPosition.z - neutralPosition.z
//             );

//             // Debugging: Display hand-relative position
//             Debug.Log($"Hand Position: {handRelativePosition}");

//             // Adjust forward/backward movement (z-axis)
//             float forwardBackwardSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
//             {
//                 forwardBackwardSpeed = Mathf.Clamp(
//                     (Mathf.Abs(handRelativePosition.z) - neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
//                     0f, 1f
//                 ) * zAmplifier * (handRelativePosition.z > 0 ? 1f : -1f) * maxSpeed;
//             }

//             // Adjust rotation based on x-axis position (direct scaling to hand position)
//             float rotationSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.x) > neutralZoneRadiusX)
//             {
//                 float distanceFromNeutral = Mathf.Abs(handRelativePosition.x) - neutralZoneRadiusX;
//                 float rotationMultiplier = 4f; // Amplifies rotation responsiveness
//                 rotationSpeed = Mathf.Sign(handRelativePosition.x) * distanceFromNeutral * baseRotationSpeed * rotationMultiplier;
//             }

//             // Apply movement and rotation
//             CharacterController characterController = player.GetComponent<CharacterController>();
//             if (characterController != null)
//             {
//                 Vector3 movement = player.forward * forwardBackwardSpeed * Time.deltaTime;
//                 characterController.Move(movement);
//             }
//             else
//             {
//                 Debug.LogError("CharacterController not found on the player!");
//             }

//             player.Rotate(0, rotationSpeed * Time.deltaTime, 0);

//             // Jump detection (y-axis)
//             if (!isJumping && handRelativePosition.y > jumpThreshold)
//             {
//                 isJumping = true;
//                 Debug.Log("Jump detected!");
//                 Rigidbody rb = player.GetComponent<Rigidbody>();
//                 if (rb != null)
//                 {
//                     rb.velocity = new Vector3(rb.velocity.x, Mathf.Sqrt(2 * jumpForce * Physics.gravity.magnitude), rb.velocity.z);
//                 }
//             }
//             else if (isJumping && handRelativePosition.y <= jumpThreshold)
//             {
//                 isJumping = false;
//                 Debug.Log("Landed!");
//             }

//             // Grab detection
//             if (firstHand.GrabStrength > grabThreshold)
//             {
//                 Debug.Log("Grab detected!");
//             }
//         }
//         else
//         {
//             Debug.Log("No hands detected.");
//         }
//     }

//     // <summary>
//     // Checks if the player is making a grab gesture.
//     // </summary>
//     // <returns>True if the grab strength exceeds the threshold, false otherwise.</returns>
//     public bool IsGrabbing()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Return true if the grab strength exceeds the threshold
//             return firstHand.GrabStrength > grabThreshold;
//         }

//         return false;
//     }
// }


// using UnityEngine;
// using Leap;

// public class HandGestureController : MonoBehaviour
// {
//     private Controller leapController; // Leap Motion controller
//     public Transform player; // Reference to player Transform

//     // Movement parameters
//     public float moveSpeed = 5f; // Base movement speed
//     public float rotationSpeed = 100f; // Rotation speed
//     public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Neutral hand position
//     public float neutralZoneRadius = 0.05f; // Neutral zone size
//     public float grabThreshold = 0.8f; // Threshold for detecting a grab gesture

//     void Start()
//     {
//         leapController = new Controller(); // Initialize Leap Motion controller
//     }

//     void Update()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Calculate hand position relative to the neutral position
//             Vector3 handRelativePosition = new Vector3(
//                 firstHand.PalmPosition.x - neutralPosition.x,
//                 firstHand.PalmPosition.y - neutralPosition.y,
//                 firstHand.PalmPosition.z - neutralPosition.z
//             );

//             // Debugging: Display hand-relative position
//             Debug.Log($"Hand Position: {handRelativePosition}");

//             // Forward/backward movement (Z-axis)
//             float forwardBackwardSpeed = 0f;
//             if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadius)
//             {
//                 forwardBackwardSpeed = Mathf.Sign(handRelativePosition.z) * moveSpeed;
//             }

//             // Rotation (X-axis)
//             float rotation = 0f;
//             if (Mathf.Abs(handRelativePosition.x) > neutralZoneRadius)
//             {
//                 rotation = Mathf.Sign(handRelativePosition.x) * rotationSpeed;
//             }

//             // Apply movement and rotation
//             CharacterController characterController = player.GetComponent<CharacterController>();
//             if (characterController != null)
//             {
//                 Vector3 movement = player.forward * forwardBackwardSpeed * Time.deltaTime;
//                 characterController.Move(movement);
//             }
//             else
//             {
//                 Debug.LogError("CharacterController not found on the player!");
//             }

//             player.Rotate(0, rotation * Time.deltaTime, 0);

//             // Grab detection
//             if (IsGrabbing())
//             {
//                 Debug.Log("Grab detected!");
//                 HandleGrab();
//             }
//         }
//         else
//         {
//             Debug.Log("No hands detected.");
//         }
//     }

//     // Method to check if the hand is grabbing
//     public bool IsGrabbing()
//     {
//         // Get the current frame from the Leap Motion controller
//         Frame frame = leapController.Frame();

//         // Ensure there is at least one hand detected
//         if (frame.Hands.Count > 0)
//         {
//             Hand firstHand = frame.Hands[0];

//             // Return true if the grab strength exceeds the threshold
//             return firstHand.GrabStrength > grabThreshold;
//         }

//         return false;
//     }

//     // Method to handle grab actions
//     private void HandleGrab()
//     {
//         // Placeholder for grab logic
//         Debug.Log("Handle grab logic here, e.g., picking up an object.");
//     }
// }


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
