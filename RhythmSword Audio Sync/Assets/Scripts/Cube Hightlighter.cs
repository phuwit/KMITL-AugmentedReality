using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Collections;

public class CubeHightlighter: MonoBehaviour
{
    private int lastBeat = 0;

    [SerializeField]
    private double startAudioIn = 0.1f;
    [SerializeField]
    private double firstBeatDelaySec;
    [SerializeField]
    private double bpm;
    [SerializeField]
    private double bpmMultiplier = 1f;
    [SerializeField]
    private double beatOffset = 0;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private List<GameObject> beatVisualiser;
    [SerializeField]
    private Material activeMaterial;
    [SerializeField]
    private Material inactiveMaterial;

    private double GetSecondsPerBeat () => 60.0f / (bpm * bpmMultiplier);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.PlayScheduled(AudioSettings.dspTime + startAudioIn);
        // StartCoroutine(HightlightCubesWithTimer());
    }

    // Update is called once per frame
    void Update()
    {
        HightlightCubesCheckOnEachFrame();
    }

    void HightlightCubesCheckOnEachFrame()
    {
        if((audioSource.timeSamples / audioSource.clip.frequency) < (startAudioIn + firstBeatDelaySec)) return;

        int currentBeat = (int) Math.Floor(audioSource.timeSamples / (audioSource.clip.frequency * GetSecondsPerBeat()) + beatOffset);
        if(lastBeat == currentBeat) return;

        lastBeat = currentBeat;
        int visualiserCurrentIdx = currentBeat % beatVisualiser.Count;
        int visualiserLastIdx = (visualiserCurrentIdx + beatVisualiser.Count - 1) % beatVisualiser.Count;
        // UnityEngine.Debug.Log(visualiserCurrentIdx);
        // UnityEngine.Debug.Log(visualiserLastIdx);
        beatVisualiser[visualiserCurrentIdx].GetComponent<MeshRenderer>().material = activeMaterial;
        beatVisualiser[visualiserLastIdx].GetComponent<MeshRenderer>().material = inactiveMaterial;
    }

    // IEnumerator HightlightCubesWithTimer()
    // {
    //     yield return new WaitForSecondsRealtime((float)(startAudioIn + firstBeatDelaySec));
    //     while(true)
    //     {
    //         int currentBeat = (int) Math.Floor(audioSource.timeSamples / (audioSource.clip.frequency * GetSecondsPerBeat()) + beatOffset);
    //         int visualiserCurrentIdx = currentBeat % beatVisualiser.Count;
    //         int visualiserLastIdx = (visualiserCurrentIdx + beatVisualiser.Count - 1) % beatVisualiser.Count;
    //         // UnityEngine.Debug.Log(visualiserCurrentIdx);
    //         // UnityEngine.Debug.Log(visualiserLastIdx);
    //         beatVisualiser[visualiserCurrentIdx].GetComponent<MeshRenderer>().material = activeMaterial;
    //         beatVisualiser[visualiserLastIdx].GetComponent<MeshRenderer>().material = inactiveMaterial;

    //         yield return new WaitForSecondsRealtime((float)GetSecondsPerBeat());
    //     }
    // }
}
