using UnityEngine;



public class ChampionVoicelineController : MonoBehaviour
{
    public AudioSource vlSource;
    public AudioSource painEffort;
    public ChampionData data
    {
        get
        {
            return transform.root.GetComponent<ChampionBase>().championData;
        }
    }

    public float minPitch;
    public float maxPitch;

    public void PlayParry(ParryType type)
    {
        PlayClip(type == ParryType.Normal ? data.parry : data.perfectParry);
    }

    public void PlayDodge()
    {
        PlayClip(data.perfectDodge);
    }

    public void PlayHurt()
    {
        if (data.hurtClips.Length > 0)
            PlayClip(data.hurtClips[Random.Range(0, data.hurtClips.Length)], painEffort);
    }

    public void PlayClip(AudioClip clip)
    {
        PlayClip(clip, vlSource);
    }

    public void PlayClip(AudioClip clip, AudioSource src)
    {
        //src.pitch = Random.Range(minPitch, maxPitch);
        src.clip = clip;
        src.Play();
    }
}
