using UnityEngine;

public class ChampionAudioController : MonoBehaviour
{
    public AudioSource movement, character, action, perfectAddition;

    public AudioClip walk, parry, dodge, perfectParry, perfectDodge, stanceBreak;

    public void PlayWalk()
    {
        movement.PlayOneShot(walk);
    }

    public void PlayParry(ParryType type)
    {
        if (type == ParryType.Perfect)
        {
            PlayPerfectParry();
        }
        action.PlayOneShot(parry);
    }

    public void PlayDodge()
    {
        action.PlayOneShot(dodge);
    }

    public void PlayPerfectParry()
    {
        perfectAddition.PlayOneShot(perfectParry);
    }

    public void PlayPerfectDodge()
    {
        perfectAddition.PlayOneShot(perfectDodge);
    }

    public void PlayStanceBreak()
    {
        character.PlayOneShot(stanceBreak);
    }
}
