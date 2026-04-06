using System.Collections;
using UnityEngine;

public class ChampionAudioController : MonoBehaviour
{
    public AudioSource character, action, perfectAddition;

    public AudioClip dodge, perfectParry, perfectDodge, stanceBreak;

    public AudioClip[] parry;

    public AudioClip death;

    public AudioClip[] lightExertion, heavyExertion;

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

    public void PlayClip(AudioClip clip, AudioSource src, float tempVolume = -1f)
    {
        //src.pitch = Random.Range(minPitch, maxPitch);
        float currentVolume = src.volume;
        if (tempVolume != -1f)
        {
            src.volume = tempVolume;
        }
        src.clip = clip;
        src.Play();
        StartCoroutine(ResetVolume(currentVolume, clip.length, src));
    }

    public IEnumerator ResetVolume(float vol, float length, AudioSource src)
    {
        yield return new WaitForSeconds(length);
        src.volume = vol;
    }

    public void PlayMoveWindup(MoveData move)
    {
        if (move.windupSFX.Count == 0) return;
        PlayClip(move.windupSFX[Random.Range(0, move.windupSFX.Count)], action);
    }

    public void PlayMoveHit(MoveData move)
    {
        if (move.hitSFX == null) return;
        PlayClip(move.hitSFX.GetRandomClip(), action);
    }

    public void PlayExertion(MoveType moveType)
    {
        AudioClip[] clips = moveType == MoveType.Light ? lightExertion : heavyExertion;
        if (clips.Length == 0) return;
        PlayClip(clips[Random.Range(0, clips.Length)], character, 0.2f);
    }
}
