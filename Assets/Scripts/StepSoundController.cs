using UnityEngine;
using extOSC;

public class StepSoundController : MonoBehaviour
{
    public OSCTransmitter transmitter; // OSC transmitter for sending messages
    public Transform playerTransform;  // Reference to the player's Transform

    private Vector3 lastPosition; // Track the player's last position
    private bool isMoving = false; // Track whether the player is currently moving

    void Start()
    {
        // Initialize the last position to the player's initial position
        lastPosition = playerTransform.position;
    }

    void Update()
    {
        // Calculate player movement distance
        float movementDistance = Vector3.Distance(playerTransform.position, lastPosition);

        // If movement is detected
        if (movementDistance > 0.01f && !isMoving)
        {
            isMoving = true;
            StartStepSound();
        }
        // If player has stopped moving
        else if (movementDistance <= 0.01f && isMoving)
        {
            isMoving = false;
            StopStepSound();
        }

        // Update the last position
        lastPosition = playerTransform.position;
    }

    private void StartStepSound()
    {
        if (transmitter != null)
        {
            // Start step sound
            var stepMessage = new OSCMessage("/NF/play/stepSound");
            stepMessage.AddValue(OSCValue.Int(3)); // Channel 3 for step sound
            transmitter.Send(stepMessage);

            // Set elevation to -90 degrees
            var elevMessage = new OSCMessage("/adm/obj/3/elev");
            elevMessage.AddValue(OSCValue.Float(-90f)); // Elevation angle
            transmitter.Send(elevMessage);

            Debug.Log("Sent step sound start message: /NF/play/stepSound and elevation /adm/obj/3/elev -90°");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in StepSoundController!");
        }
    }

    private void StopStepSound()
    {
        if (transmitter != null)
        {
            // Stop step sound
            var stepMessage = new OSCMessage("/NF/play/stepSound");
            stepMessage.AddValue(OSCValue.Int(0)); // Stop the step sound
            transmitter.Send(stepMessage);

            Debug.Log("Sent step sound stop message: /NF/play/stepSound");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in StepSoundController!");
        }
    }
}
