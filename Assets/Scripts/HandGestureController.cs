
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


using UnityEngine;
using Leap;

public class HandGestureController : MonoBehaviour
{
    private Controller leapController; // Leap Motion controller
    public Transform player; // Reference to player Transform

    // Movement parameters
    public float maxSpeed = 5f; // Max walk speed
    public float sprintSpeed = 8f; // Max sprint speed
    public float baseRotationSpeed = 147f; // Increased rotation speed (40% more)
    public Vector3 neutralPosition = new Vector3(0, 0.3f, 0.15f); // Adjusted neutral position
    public float zAmplifier = 4f; // Amplifies z-axis movement
    public float neutralZoneRadiusZ = 0.08448f; // Reduced by 20% (original * 0.8)

    public float neutralZoneRadiusX = 0.05f; // Neutral zone for x-axis rotation
    public float rotationLockThreshold = 0.03f; // Lock rotation to x-axis position
    public float jumpThreshold = 0.125f; // Jump threshold
    public float jumpForce = 300f; // Jump force
    public float grabThreshold = 0.8f; // Grab strength threshold for grabbing

    private bool isJumping = false; // Track jumping state

    void Start()
    {
        leapController = new Controller(); // Initialize Leap Motion controller
    }

    void Update()
    {
        // Get the current frame from the Leap Motion controller
        Frame frame = leapController.Frame();

        // Ensure there is at least one hand detected
        if (frame.Hands.Count > 0)
        {
            Hand firstHand = frame.Hands[0];

            // Calculate hand position relative to the neutral position
            Vector3 handRelativePosition = new Vector3(
                firstHand.PalmPosition.x - neutralPosition.x,
                firstHand.PalmPosition.y - neutralPosition.y,
                firstHand.PalmPosition.z - neutralPosition.z
            );

            // Debugging: Display hand-relative position
            Debug.Log($"Hand Position: {handRelativePosition}");

            // // Adjust forward/backward movement (z-axis)
            // float forwardBackwardSpeed = 0f;
            // if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
            // {
            //     forwardBackwardSpeed = Mathf.Clamp(
            //         (handRelativePosition.z * zAmplifier - Mathf.Sign(handRelativePosition.z) * neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
            //         -1f, 1f
            //     ) * (handRelativePosition.z > 0 ? maxSpeed : -maxSpeed);
            // }

            // // Apply sprint scaling
            // if (Mathf.Abs(forwardBackwardSpeed) > maxSpeed * 0.8f)
            // {
            //     forwardBackwardSpeed = Mathf.Clamp(forwardBackwardSpeed, -sprintSpeed, sprintSpeed);
            // }

            // Adjust forward/backward movement (z-axis)
            float forwardBackwardSpeed = 0f;
            if (Mathf.Abs(handRelativePosition.z) > neutralZoneRadiusZ)
            {
                forwardBackwardSpeed = Mathf.Clamp(
                    (Mathf.Abs(handRelativePosition.z) - neutralZoneRadiusZ) / (1 - neutralZoneRadiusZ),
                    0f, 1f
                ) * zAmplifier * (handRelativePosition.z > 0 ? 1f : -1f) * maxSpeed;
            }


            // Adjust rotation based on x-axis position (lock rotation)
            // Adjust rotation based on x-axis position (direct scaling to hand position)
            float rotationSpeed = 0f;
            if (Mathf.Abs(handRelativePosition.x) > neutralZoneRadiusX)
            {
                float distanceFromNeutral = Mathf.Abs(handRelativePosition.x) - neutralZoneRadiusX;
                float rotationMultiplier = 4f; // Amplifies rotation responsiveness
                rotationSpeed = Mathf.Sign(handRelativePosition.x) * distanceFromNeutral * baseRotationSpeed * rotationMultiplier;
            }


            // Apply movement and rotation
            //player.position += player.forward * forwardBackwardSpeed * Time.deltaTime;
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

            // Jump detection (y-axis)
            // Jump detection (y-axis)
            if (!isJumping && handRelativePosition.y > jumpThreshold)
            {
                isJumping = true;
                Debug.Log("Jump detected!");
                Rigidbody rb = player.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.velocity = new Vector3(rb.velocity.x, Mathf.Sqrt(2 * jumpForce * Physics.gravity.magnitude), rb.velocity.z);
                }
            }
            else if (isJumping && handRelativePosition.y <= jumpThreshold)
            {
                isJumping = false;
                Debug.Log("Landed!");
            }


            // Grab detection
            if (firstHand.GrabStrength > grabThreshold)
            {
                Debug.Log("Grab detected!");
                // Add grab logic
            }
        }
        else
        {
            Debug.Log("No hands detected.");
        }
    }
}
