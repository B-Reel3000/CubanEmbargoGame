using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{



    public AudioSource musicSource;
    public AudioClip[] tracks; // Holds all your music tracks

    public void PlayTrack(int trackIndex)
    {
        if (musicSource == null || trackIndex < 0 || trackIndex >= tracks.Length)
            return;

        // Force-stop every AudioSource currently playing in the scene
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            source.Stop();
        }

        musicSource.clip = tracks[trackIndex];
        musicSource.Play();
    }





}
