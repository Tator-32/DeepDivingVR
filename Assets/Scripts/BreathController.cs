using System;
using UnityEngine;
using XCharts.Runtime;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO.Ports;

public class BreathController : MonoBehaviour
{
    public ParticleSystem bubbles = null;
    public AudioSource bbAudio = null;
    public int maxVolume = 1;
    public GetSerialData data = null;
    //Breath Bubbles

    void Awake()
    {
        bbAudio.loop = true;
    }

    void Update()
    {
        int breathSignal = data.breathSignal;
        if (breathSignal >= 0 && breathSignal < 120)
        {
            Debug.Log(breathSignal);
            float signalRelative = (float)breathSignal / 100.0f;
            bubbles.maxParticles = (int)(100.0f * signalRelative);
            bubbles.playbackSpeed = 0.8f + 0.2f * signalRelative;
            bbAudio.volume = (float)maxVolume * signalRelative;
        }
    }
}
