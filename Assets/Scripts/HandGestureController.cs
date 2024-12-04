using UnityEngine;
using Leap;  // Ensure the Leap namespace is included

public class HandGestureController : MonoBehaviour
{
    private Controller leapController;  // The Leap Motion controller
    public Transform player;  // Reference to the player Transform (from PlayerController)
    public float moveSpeed = 5f;  // Player movement speed
    public float rotationSpeed = 200f;  // Player rotation speed

void Start()
    {
        // Initialize the Leap Motion controller
        leapController = new Controller();
    }

    void Update()
    {
        // Get the current frame from the Leap Motion controller
        Frame frame = leapController.Frame();

        // Check if there are hands detected in the frame
        if (frame.Hands.Count > 0)
        {
            Hand firstHand = frame.Hands[0];

            // Create a Unity Vector3 from the Leap Motion hand direction (x, y, z)
            Vector3 handDirectionUnity = new Vector3(firstHand.Direction.x, firstHand.Direction.y, firstHand.Direction.z);

            // Left/Right movement based on hand direction (x-axis)
            if (handDirectionUnity.x < -0.3f)  // Threshold for left movement
            {
                player.Rotate(0, -rotationSpeed * Time.deltaTime, 0);  // Rotate left
            }
            else if (handDirectionUnity.x > 0.3f)  // Threshold for right movement
            {
                player.Rotate(0, rotationSpeed * Time.deltaTime, 0);  // Rotate right
            }

            // Forward movement based on hand direction (z-axis)
            if (handDirectionUnity.z > 0.3f)  // Threshold for forward movement
            {
                Vector3 forwardMove = player.forward * moveSpeed * Time.deltaTime;
                player.position += forwardMove;  // Move the player forward
            }
        }
    }


}