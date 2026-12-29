using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArenaAudio : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] private AudioClip startClip;
    [SerializeField] private AudioClip gameplayLoopClip;

    [Header("Volumes")]
    [SerializeField, Range(0f, 1f)] private float startVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float loopVolume = 0.35f;

    private AudioSource startSource;
    private AudioSource loopSource;

    private void Awake()
    {
        startSource = gameObject.AddComponent<AudioSource>();
        startSource.playOnAwake = false;
        startSource.loop = false;
        startSource.volume = startVolume;

        loopSource = gameObject.AddComponent<AudioSource>();
        loopSource.playOnAwake = false;
        loopSource.loop = true;
        loopSource.volume = loopVolume;
    }

    private void Start()
    {
        if (startClip != null)
        {
            startSource.PlayOneShot(startClip, startVolume);
        }

        if (gameplayLoopClip != null)
        {
            loopSource.clip = gameplayLoopClip;
            loopSource.Play();
        }
    }
}
