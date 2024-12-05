using UnityEngine;
using extOSC;

public class TorchSoundController : MonoBehaviour
{
    public OSCTransmitter transmitter; // Reference to the extOSC transmitter
    public float maxDistance = 10f; // Maximum distance to hear torches
    public float minVolumeDistance = 3f; // Distance for maximum volume
    public GameObject torchPrefab; // Prefab reference for torches
    public int torchChannelStart = 5; // Starting OSC channel for torches

    private GameObject[] torches;

    void Start()
    {
        // Find all torches in the scene
        torches = GameObject.FindGameObjectsWithTag("TorchHighPoly");
    }

    void Update()
    {
        foreach (GameObject torch in torches)
        {
            SendTorchSoundData(torch);
        }
    }

    private void SendTorchSoundData(GameObject torch)
    {
        Vector3 playerToTorch = torch.transform.position - transform.position;
        float distance = playerToTorch.magnitude;

        if (distance <= maxDistance)
        {
            // Calculate azimuth
            float azimuth = Mathf.Atan2(playerToTorch.z, playerToTorch.x) * Mathf.Rad2Deg;

            // Calculate volume based on distance
            float volume = Mathf.Clamp(1f - (distance - minVolumeDistance) / (maxDistance - minVolumeDistance), 0f, 1f);

            // Determine unique channel for each torch
            int torchChannel = torchChannelStart + torch.GetInstanceID() % 1000; // Ensures unique channels

            // Send OSC message
            if (transmitter != null)
            {
                var message = new OSCMessage("/NF/play/torchSound");
                message.AddValue(OSCValue.Int(torchChannel)); // Torch-specific channel
                message.AddValue(OSCValue.Float(azimuth));    // Azimuth angle
                message.AddValue(OSCValue.Float(volume));     // Volume level
                transmitter.Send(message);

                Debug.Log($"Sent OSC message for torch: Channel {torchChannel}, Azimuth {azimuth}, Volume {volume}");
            }
            else
            {
                Debug.LogError("OSCTransmitter is not assigned in TorchSoundController!");
            }
        }
    }
}
