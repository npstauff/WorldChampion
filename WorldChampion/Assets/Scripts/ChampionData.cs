using UnityEngine;

[CreateAssetMenu(fileName = "ChampionData", menuName = "Scriptable Objects/ChampionData")]
public class ChampionData : ScriptableObject
{
    public string championName;
    public string championDescription;
    public ChampionClass championClass;
    public Moveset moveset;
    public GameObject prefab;
    public AnimationClip hitstunAnimation;
    public AnimationClip hitstunAnimationUnique;
    public AnimationClip dodgeAnimation;
    public AnimationClip parryAnimation;

    public int health = 100;
    public int stamina = 100;
    public int dodgeLength = 500; // In milliseconds

    public int dodgeWindow = 300;
    public int perfectDodgeWindow = 150;

    public int counterWindow = 200; //The time after a successful parry during which the champion can perform a counterattack, in milliseconds
    public int parryWindow = 300; //The time before an incoming attack during which the champion can perform a parry, in milliseconds
    public int perfectParryWindow = 150; //The time before an incoming attack during which the champion can perform a perfect parry, in milliseconds

    public int stanceBreakTime = 1200; // The time in milliseconds that a champion is in a stance break after being hit by a stance-breaking attack


    public AudioClip[] hurtClips;

    public AudioClip parry, perfectParry;
    public AudioClip perfectDodge;

    [Header("Cosmetics")]
    public Sprite image;
    public Sprite flag;
}
