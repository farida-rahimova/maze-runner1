using UnityEngine;
using System.Collections.Generic;
using extOSC;

public class TorchSoundController : MonoBehaviour
{
    public OSCTransmitter transmitter; // OSC transmitter for sending messages
    public Transform player; // Player's transform
    public float maxProximityDistance = 10f; // Maximum distance to detect torches
    public int maxTorches = 6; // Maximum number of torches to handle at a time

    private int[] torchChannels = { 6, 7, 8, 9, 10, 11 }; // Channels for up to 6 torches
    private Dictionary<GameObject, int> torchChannelMap = new Dictionary<GameObject, int>(); // Maps torches to channels
    private List<GameObject> activeTorches = new List<GameObject>(); // Torches currently playing sound

    void Update()
    {
        HandleTorchSounds();
    }

    void HandleTorchSounds()
    {
        // Find all torches with the "Torch" tag
        GameObject[] allTorches = GameObject.FindGameObjectsWithTag("Torch");

        // Filter torches by proximity
        List<GameObject> currentTorches = new List<GameObject>();
        foreach (GameObject torch in allTorches)
        {
            float distance = Vector3.Distance(player.position, torch.transform.position);
            if (distance <= maxProximityDistance)
            {
                currentTorches.Add(torch);
            }
        }

        // Stop sounds for torches no longer in proximity
        foreach (var torch in activeTorches)
        {
            if (!currentTorches.Contains(torch))
            {
                StopTorchSound(torch);
            }
        }

        // Play sounds for new torches in proximity, limit to maxTorches
        int torchCount = 0;
        foreach (var torch in currentTorches)
        {
            if (!activeTorches.Contains(torch) && torchCount < maxTorches)
            {
                PlayTorchSound(torch);
                torchCount++;
            }
        }

        // Update the list of active torches
        activeTorches = currentTorches;
    }

    void PlayTorchSound(GameObject torch)
    {
        // Assign a channel to the torch if it doesn't already have one
        if (!torchChannelMap.ContainsKey(torch))
        {
            int channel = torchChannels[torchChannelMap.Count % torchChannels.Length];
            torchChannelMap[torch] = channel;
        }

        int assignedChannel = torchChannelMap[torch];

        // Calculate spatial parameters (azimuth, elevation, distance)
        Vector3 directionToTorch = (torch.transform.position - player.position).normalized;
        float azimuth = Mathf.Atan2(directionToTorch.z, directionToTorch.x) * Mathf.Rad2Deg;
        float elevation = Mathf.Asin(directionToTorch.y / directionToTorch.magnitude) * Mathf.Rad2Deg;
        float distance = Vector3.Distance(player.position, torch.transform.position);

        // Normalize azimuth to range [-180, 180]
        if (azimuth > 180) azimuth -= 360;
        azimuth = azimuth * -1;

        // Send play message
        var playMessage = new OSCMessage("/NF/play/torchSound");
        playMessage.AddValue(OSCValue.Int(assignedChannel));
        transmitter.Send(playMessage);

        // Send ADM message
        var admMessage = new OSCMessage($"/adm/obj/{assignedChannel}/aed");
        admMessage.AddValue(OSCValue.Float(azimuth)); // Azimuth
        admMessage.AddValue(OSCValue.Float(elevation)); // Elevation
        admMessage.AddValue(OSCValue.Float(distance)); // Distance
        transmitter.Send(admMessage);

        Debug.Log($"Torch {torch.name} playing sound: Channel: {assignedChannel}, Azimuth: {azimuth}, Elevation: {elevation}, Distance: {distance}");
    }

    void StopTorchSound(GameObject torch)
    {
        if (torchChannelMap.TryGetValue(torch, out int channel))
        {
            // Send stop message for the specific channel
            var stopMessage = new OSCMessage("/NF/stop/torchSound");
            stopMessage.AddValue(OSCValue.Int(channel));
            transmitter.Send(stopMessage);

            // Remove the torch from the channel map
            torchChannelMap.Remove(torch);

            Debug.Log($"Torch {torch.name} stopped playing sound on Channel: {channel}");
        }
    }
}
