using UnityEngine;

public class FootstepSounds : MonoBehaviour
{
    public AudioSource movement;

    public AudioClip[] walkSounds;
    public void PlayWalk()
    {
        movement.PlayOneShot(walkSounds[Random.Range(0, walkSounds.Length)]);
    }
}
