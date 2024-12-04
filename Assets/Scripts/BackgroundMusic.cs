using UnityEngine;
using extOSC;

public class BackgroundMusicController : MonoBehaviour
{
    public OSCTransmitter transmitter;

    void Start()
    {
        PlayMusic();
    }

    public void StopMusic()
    {
        var message = new OSCMessage("/NF/play/music");
        message.AddValue(OSCValue.Int(4)); // Channel 4
        transmitter.Send(message);
    }

    private void PlayMusic()
    {
        var message = new OSCMessage("/NF/play/music");
        message.AddValue(OSCValue.Int(4)); // Channel 4
        transmitter.Send(message);
    }
}
