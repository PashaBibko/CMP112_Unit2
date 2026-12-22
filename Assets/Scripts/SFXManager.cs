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

    [SerializeField] private AudioSource SfxSource;

    private void Awake()
    {
        if (sInstance != null)
            Debug.LogError("Multiple SFX managers detected");

        sInstance = this;
    }

    public static void Play(Sfx sfx) => sInstance?.PlayInternal(sfx);

    private void PlayInternal(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.ImpactLight:
                SfxSource.PlayOneShot(LightImpactSounds[Random.Range(0, LightImpactSounds.Length)]);
                break;
            
            case Sfx.ImpactHeavy:
                SfxSource.PlayOneShot(HeavyImpactSounds[Random.Range(0, HeavyImpactSounds.Length)]);
                break;
            
            default:
                throw new Exception("Unknown sfx type");
        }
    }
}
