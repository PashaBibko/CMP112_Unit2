using System;
using UnityEngine;
using Random = UnityEngine.Random;

public enum Sfx
{
    ImpactHeavy,
    ImpactLight
}

[RequireComponent(typeof(AudioSource))]
public class SfxManager : MonoBehaviour
{
    private static SfxManager sInstance;

    [SerializeField] private AudioClip[] LightImpactSounds;
    [SerializeField] private AudioClip[] HeavyImpactSounds;

    private AudioSource mSource;

    private void Awake()
    {
        if (sInstance != null)
            Debug.LogError("Multiple SFX managers detected");

        mSource = GetComponent<AudioSource>();
        sInstance = this;
    }

    public static void Play(Sfx sfx) => sInstance?.PlayInternal(sfx);

    private void PlayInternal(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.ImpactLight:
                mSource.PlayOneShot(LightImpactSounds[Random.Range(0, LightImpactSounds.Length)]);
                break;
            
            case Sfx.ImpactHeavy:
                mSource.PlayOneShot(HeavyImpactSounds[Random.Range(0, HeavyImpactSounds.Length)]);
                break;
            
            default:
                throw new Exception("Unknown sfx type");
        }
    }
}
