using UnityEngine;

public class MicrophoneInput : MonoBehaviour
{
    AudioClip micClip;
    string micDevice;
    const int SAMPLE_RATE = 44100;
    const int BUFFER_SECONDS = 1;

    public float Amplitude { get; private set; }

    void Start()
    {
        if (Microphone.devices.Length == 0) return;
        micDevice = Microphone.devices[0];
        micClip = Microphone.Start(micDevice, true, BUFFER_SECONDS, SAMPLE_RATE);
    }

    void Update()
    {
        Amplitude = GetAmplitude();
    }

    float GetAmplitude()
    {
        if (micClip == null) return 0f;

        int micPos = Microphone.GetPosition(micDevice);
        if (micPos < 128) return 0f; // not enough data yet

        float[] samples = new float[128];
        micClip.GetData(samples, micPos - 128);

        float sum = 0f;
        foreach (float s in samples) sum += Mathf.Abs(s);
        return sum / samples.Length;
    }

    void OnDestroy()
    {
        if (Microphone.IsRecording(micDevice))
            Microphone.End(micDevice);
    }
}