// using UnityEngine;
// using extOSC;

// public class BackgroundMusicController : MonoBehaviour
// {
//     public OSCTransmitter transmitter; // Reference the OSCManager's transmitter

//     void Start()
//     {
//         PlayMusic();
//     }

//     public void StopMusic()
//     {
//         if (transmitter != null)
//         {
//             var message = new OSCMessage("/NF/play/music");
//             message.AddValue(OSCValue.Int(4)); // Channel 4
//             transmitter.Send(message);
//         }
//         else
//         {
//             Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
//         }
//     }

//     private void PlayMusic()
//     {
//         if (transmitter != null)
//         {
//             var message = new OSCMessage("/NF/play/music");
//             message.AddValue(OSCValue.Int(4)); // Channel 4
//             transmitter.Send(message);

//             Debug.Log("OSC Message Sent: /NF/play/music, Channel: 4");
//         }
//         else
//         {
//             Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
//         }
//     }

// }


// using UnityEngine;
// using extOSC;

// public class BackgroundMusicController : MonoBehaviour
// {
//     public OSCTransmitter transmitter; // Reference to the extOSC transmitter

//     void Start()
//     {
//         PlayMusic(); // Automatically play music when the game starts
//     }

//     public void StopMusic()
//     {
//         if (transmitter != null)
//         {
//             var message = new OSCMessage("/NF/play/music");
//             message.AddValue(OSCValue.Int(4)); // Channel 4
//             transmitter.Send(message);
//             Debug.Log("Sent OSC message to stop background music: /NF/play/music");
//         }
//         else
//         {
//             Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
//         }
//     }

//     private void PlayMusic()
//     {
//         if (transmitter != null)
//         {
//             var message = new OSCMessage("/NF/play/music");
//             message.AddValue(OSCValue.Int(4)); // Channel 4
//             transmitter.Send(message);
//             Debug.Log("Sent OSC message to start background music: /NF/play/music");
//         }
//         else
//         {
//             Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
//         }
//     }
// }


using UnityEngine;
using extOSC;
using System.Collections;

public class BackgroundMusicController : MonoBehaviour
{
    public OSCTransmitter transmitter; // Reference to the extOSC transmitter

    void Start()
    {
        // Start the coroutine to delay the background music
        StartCoroutine(DelayedPlayMusic(1f)); // 1-second delay
    }

    private IEnumerator DelayedPlayMusic(float delay)
    {
        yield return new WaitForSeconds(delay); // Wait for the specified delay
        PlayMusic();
    }

    public void StopMusic()
    {
        if (transmitter != null)
        {
            var message = new OSCMessage("/NF/play/music");
            message.AddValue(OSCValue.Int(0)); // Sending 0 to stop the music
            transmitter.Send(message);
            Debug.Log("Sent OSC message to stop background music: /NF/play/music");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
        }
    }

    private void PlayMusic()
    {
        if (transmitter != null)
        {
            var message = new OSCMessage("/NF/play/music");
            message.AddValue(OSCValue.Int(4)); // Channel 4
            transmitter.Send(message);
            Debug.Log("Sent OSC message to start background music: /NF/play/music");
        }
        else
        {
            Debug.LogError("OSCTransmitter is not assigned in BackgroundMusicController!");
        }
    }

    void OnApplicationQuit()
    {
        StopMusic();
    }
}

