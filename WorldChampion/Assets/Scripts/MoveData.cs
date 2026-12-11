using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;

public enum EffectHand
{
    Left,
    Right
}

[CreateAssetMenu(fileName = "MoveData", menuName = "Scriptable Objects/MoveData")]
//[System.Serializable]
public class MoveData : ScriptableObject
{
    [Header("Move Information")]
    public string moveName;
    public string moveDescription;

    public string moveID;
    public MoveType moveType;

    [Header("Move Stats/Props")]
    public int damage;

    /// <summary>
    /// The time the move takes, in milliseconds.
    /// </summary>
    public int timeToComplete;

    /// <summary>
    /// Stamina cost out of 100
    /// </summary>
    public float staminaCost;

    [Tooltip("The amount of knockback this move applies to the opponent. Equal to the number of meters they should move")]
    public float knockback;
    public List<MoveProperty> properties = new List<MoveProperty>();
    public int hyperArmorActiveFramesStart;
    public bool isStanceBreak;

    public EffectHand hand;
    [Header("Movement")]
    public bool hasForwardMovement;
    public float forwardMovement;

    [Header("Follow-Up Options")]

    /// <summary>
    /// The ways this move can chain into its follow-up options.
    /// </summary>
    public ChainCondition chainCondition;

    public List<MoveData> followUpOptions = new List<MoveData>();

    public List<MoveData> softFeintOptions = new List<MoveData>();

    [Header("Voicelines/Audio")]
    public bool hasVoiceline;
    public List<AudioClip> voicelines = new List<AudioClip>();

    [Range(0f, 1f)]
    public float voicelineChance; // Chance out of 1 that a voiceline will play when this move is executed
    public List<AudioClip> windupSFX;
    public ClipCollection hitSFX;

    [Header("Animation")]
    public AnimationClip animationClip;
    public int hitFrameStart;

    public Glow _glowEffect;
    [ShowIf("moveType", MoveType.Unique)]
    public bool canBeCanceled;

    public Glow GlowEffect
    {
        get
        {
            if (_glowEffect == null)
            {
                _glowEffect = Resources.Load<Glow>("DefaultGlow");
            }
            return _glowEffect;
        }

        set
        {
            if (_glowEffect != value)
            {
                _glowEffect = value;
            }
        }
    }

    public MoveData Ref
    {
        get
        {
            return Instantiate(this);
        }
    }

    public MoveData GetMove(MoveType moveType, ChainCondition condition)
    {
        if (condition == chainCondition)
        {
            return followUpOptions.Find(move => move.moveType == moveType);
        }
        else
        {
            return null;
        }
    }

    public bool HasProperty(MoveProperty prop)
    {
        return properties.Contains(prop);
    }

    public float ForwardMovementPerFrame()
    {
        float totalTime = timeToComplete / 1000f;
        float movement = forwardMovement;
        return movement * (Time.deltaTime / totalTime);
    }
}

public enum MoveType
{
    Light,
    Heavy,
    Unique,
}

public enum MoveProperty
{
    Hyperarmor,
    Undodgeable,
    Trap,
    Knockdown
}

public enum ChainCondition
{
    Always,
    OnHit,
}

