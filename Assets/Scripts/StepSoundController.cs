using UnityEngine;
using extOSC;

public class StepSoundController : MonoBehaviour
{
    public OSCTransmitter transmitter; // Reference to the extOSC transmitter
    private CharacterController playerController; // Reference to the player's CharacterController
    public float stepInterval = 0.5f; // Time between steps
    private float stepTimer = 0f; // Timer to track when to play the next step sound
    public int stepChannel = 3; // OSC channel for steps sound

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (IsPlayerMoving())
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                PlayStepSound();
                stepTimer = stepInterval; // Reset the timer
            }
        }
        else
        {
            stepTimer = 0f; // Reset the timer if the player stops moving
        }
    }

    private bool IsPlayerMoving()
    {
        // Check if the player is moving based on CharacterController velocity
        return playerController.velocity.magnitude > 0.1f;
    }

    private void PlayStepSound()
    {
        if (transmitter != null)
        {
            var message = new OSCMessage("/NF/play/stepSound");
            message.AddValue(OSCValue.Int(stepChannel)); // Channel 3 for steps
            transmitter.Send(message);
            Debug.Log("Sent OSC message for step sound: /NF/play/stepSound");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in StepSoundController!");
        }
    }
}
