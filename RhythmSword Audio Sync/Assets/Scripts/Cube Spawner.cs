using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System.Diagnostics;

public class CubeSpawner : MonoBehaviour
{
    [SerializeField]
    private double AUDIO_START_TIME = 0.5f;
    [SerializeField]
    private double bpm;
    [SerializeField]
    private double firstBeatDelaySec;
    [SerializeField]
    private AudioSource audioSource;
    [SerializeField]
    private GameObject spawnPrefab;
    [SerializeField]
    private Material onBeatMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        double secondsPerBeat = 60.0f / bpm;
        uint prefabsToSpawn = (uint) Math.Floor((audioSource.clip.length - firstBeatDelaySec) * (bpm / 60.0f));

        Stopwatch scheduleTimer = new();
        audioSource.PlayScheduled(AudioSettings.dspTime + AUDIO_START_TIME);

        List<GameObject> spawnedPrefabs = new();
        for(uint i = 0; i < prefabsToSpawn; i++)
        {
            var instance = Instantiate(spawnPrefab, new Vector3(0, 0, i * -0.75f), Quaternion.identity);
            spawnedPrefabs.Add(instance);

            float delay = (float) (AUDIO_START_TIME + firstBeatDelaySec + (i * secondsPerBeat) - (scheduleTimer.ElapsedMilliseconds / 1000));
            StartCoroutine(ApplyMaterialAfterDelay(instance, onBeatMaterial, delay));
        }

        scheduleTimer.Stop();
    }

    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator ApplyMaterialAfterDelay(GameObject prefab, Material materialAfter, float delaySec)
    {
        yield return new WaitForSecondsRealtime(delaySec);

        prefab.GetComponent<MeshRenderer>().material = onBeatMaterial;
    }
}
