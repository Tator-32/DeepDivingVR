using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HorrorSoundPlayer : MonoBehaviour
{
    public GetSerialData data = null;
    public AudioClip[] audioClips = null;
    public AudioSource player = null;
    float time = 0;
    public int heartRate = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        float probability = 0.0f;
        int HR = data.heartRate;
        //int HR = heartRate;
        if (HR < 70)
        {
            probability = 0.0f;
        }
        else if (HR >= 70 && HR < 100) 
        {
            probability = 0.1f;
        }
        else if(HR>=100&&HR<120)
        {
            probability = 0.3f;
        }
        else if(HR>=120)
        {
            probability = 0.4f;
        }
        var random = new System.Random(DateTime.Now.Millisecond);
        bool result = random.NextDouble() < probability;
        if(result && time > 2.0f / probability)
        {
            player.volume = (0.5f + probability);
            player.PlayOneShot(audioClips[random.Next(0, audioClips.Length)]);
            time = 0;
        }
    }
}
