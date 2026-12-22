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
        // Logs an error if multiple instances exist at once as it meant to be a singleton
        if (sInstance != null)
            Debug.LogError("Multiple SFX managers detected");

        // Sets itself as the current instance
        sInstance = this;
    }
    
    // Allows a new instance to exist as this one has now been destroyed
    private void OnDestroy() => sInstance = null;

    // Forwards the call to the current instance of the SfxManager
    public static void Play(Sfx sfx) => sInstance?.PlayInternal(sfx);

    private void PlayInternal(Sfx sfx)
    {
        // Chooses a random sound from either the light or heavy impact sound lists depending on what Sfx
        // was passed into the function
        switch (sfx)
        {
            case Sfx.ImpactLight:
                SfxSource.PlayOneShot(LightImpactSounds[Random.Range(0, LightImpactSounds.Length)]);
                break;
            
            case Sfx.ImpactHeavy:
                SfxSource.PlayOneShot(HeavyImpactSounds[Random.Range(0, HeavyImpactSounds.Length)]);
                break;
            
            // Throws an exception if it is a new Sfx type that is not supported yet
            default:
                throw new Exception("Unknown sfx type");
        }
    }
}
