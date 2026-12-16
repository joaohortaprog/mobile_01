
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectableBase : MonoBehaviour
{
    public string compareTag = "Player";
    public ParticleSystem collectParticleSystem;
    public GameObject graphicItem;

    [Header("Sounds")]
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.CompareTag(compareTag))
        {
            Collect();
        }
    }

    protected virtual void Collect()
    {
        if (graphicItem != null)
        {
            graphicItem.SetActive(false);
        }

        OnCollect();
    }

    protected virtual void OnCollect()
    {
        if (collectParticleSystem != null)
        {
            collectParticleSystem.transform.SetParent(null);
            collectParticleSystem.Play();
        }

        PlayCollectSound();
    }

    private void PlayCollectSound()
    {
        if (audioSource == null || audioSource.clip == null)
        {
            return;
        }

        GameObject soundObject = new GameObject("CollectSound");

        soundObject.transform.position = transform.position;

        AudioSource tempAudio = soundObject.AddComponent<AudioSource>();

        tempAudio.clip = audioSource.clip;
        tempAudio.volume = audioSource.volume;
        tempAudio.pitch = audioSource.pitch;
        tempAudio.spatialBlend = audioSource.spatialBlend;
        tempAudio.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;

        tempAudio.Play();

        Destroy(soundObject,
            tempAudio.clip.length / Mathf.Max(Mathf.Abs(tempAudio.pitch), 0.01f));
    }
}
