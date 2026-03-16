using UnityEngine;

public class ChampionAudioController : MonoBehaviour
{
    public AudioSource character, action, perfectAddition;

    public AudioClip dodge, perfectParry, perfectDodge, stanceBreak;

    public AudioClip[] parry;

    public AudioClip death;


    public void PlayParry(ParryType type)
    {
        if (type == ParryType.Perfect)
        {
            PlayPerfectParry();
        }
        PlayClip(parry[Random.Range(0, parry.Length)], action);
    }

    public void PlayDeath()
    {
        PlayClip(death, action);
    }

    public void PlayDodge()
    {
        PlayClip(dodge, action);
    }

    public void PlayPerfectParry()
    {
        PlayClip(perfectParry, perfectAddition);
    }

    public void PlayPerfectDodge()
    {
        PlayClip(perfectDodge, perfectAddition);
    }

    public void PlayStanceBreak()
    {
        PlayClip(stanceBreak, character);
    }

    public void PlayClip(AudioClip clip, AudioSource src)
    {
        //src.pitch = Random.Range(minPitch, maxPitch);
        src.clip = clip;
        src.Play();
    }
}
