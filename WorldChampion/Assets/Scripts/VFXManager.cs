using FirstGearGames.SmoothCameraShaker;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.VFX;

public class VFXManager : MonoBehaviour
{
    public ActionTimer effectTimer;
    public ShakeData parryShake;
    public ShakeData perfectParryShake;

    public Volume postProcessingVolume;
    public VisualEffect shockwaveEffect;

    public int PARRY_LENGTH = 1000;

    [Header("Parry Effect Settings")]
    public float parryPostExsposure = 1f;
    public float parryContrast = 10f;
    public float perfectParryMultiplier = 2f;

    [Header("Shockwave")]
    public int defaultRingMask = 0;
    public Texture2D[] shockwaveRings;

    [Header("Hit Effect")]
    public GameObject hitEffectBase;
    public GameObject hitEffectRing;
    public GameObject hitEffectMax;
    public GameObject impactLines;

    [Header("Feint Effect")]
    public GameObject feintEffect;

    public bool doHitStop;

    [ShowIf("doHitStop")]
    public int hitFreezeTimeMS = 50;
    [ShowIf("doHitStop")]
    public int hitStopThreshold = 15;
    [ShowIf("doHitStop")]
    public int hitStopScale = 5;
    [ShowIf("doHitStop")]
    public int hitStopAddition = 100;


    public void PlayParryShake()
    {
        CameraShakerHandler.Shake(parryShake);
    }

    public void PlayPerfectParryShake()
    {
        CameraShakerHandler.Shake(perfectParryShake);
    }

    public void EitherParryShake(ParryType parryType)
    {
        switch (parryType)
        {
            case ParryType.Normal:
                PlayParryShake();
                break;
            case ParryType.Perfect:
                PlayPerfectParryShake();
                break;
            default: break;
        }
    }

    public void CreateShockwave(Vector3 position, float lifeTime = 0.3f, float maxSize = 2f, int ringMask = -1)
    {
        if (ringMask == -1)
        {
            ringMask = defaultRingMask;
        }
        else if (ringMask >= shockwaveRings.Length)
        {
            ringMask = shockwaveRings.Length - 1;
        }

        shockwaveEffect.transform.position = position;
        shockwaveEffect.SetFloat("Lifetime", lifeTime);
        shockwaveEffect.SetTexture("Mask", shockwaveRings[ringMask]);
        shockwaveEffect.SetAnimationCurve("SizeOverLife", AnimationCurve.EaseInOut(0, 0, 1, maxSize));
        shockwaveEffect.Play();
    }

    public int ScaleHitstop(int damage)
    {
        if (damage <= hitStopThreshold)
        {
            return 0;
        }
        int difference = damage - hitStopThreshold;
        int value = difference / hitStopScale;
        return Mathf.Clamp(value * 100, 0, 1000);
    }

    public void PlayFeintEffect(Transform t)
    {
        GameObject feint = Instantiate(feintEffect);
        feint.transform.parent = t;
        feint.transform.localPosition = Vector3.zero;
    }

    public void PlayHitEffect(Transform t, MoveData incomingMove, ChampionBase hitPlayer)
    {
        MoveType type = incomingMove.moveType;
        GameObject hitEffect = Instantiate(this.hitEffectBase);
        hitEffect.transform.position = t.position;



        ParticleSystem ps = hitEffect.GetComponent<ParticleSystem>();

        if (type == MoveType.Unique)
        {
            CreateShockwave(t.position, lifeTime: 0.2f, maxSize: 4f);
        }

        if (type == MoveType.Heavy)
        {
            ImpactLines(t);
            BigRing(t);
        }

        ps.Play();

        if (doHitStop)
        {

            if (ScaleHitstop(incomingMove.damage) > 0 || incomingMove.moveType == MoveType.Unique)
            {
                effectTimer.FreezeTimeForDuration(ScaleHitstop(incomingMove.damage), () =>
                {
                    if (incomingMove.knockback > 0)
                    {
                        hitPlayer.Knockback(incomingMove.knockback);
                    }
                });
                if (ScaleHitstop(incomingMove.damage) > 0)
                {
                    ObjectShaker shaker = hitPlayer.GetComponent<ObjectShaker>();
                    shaker.enabled = true;
                    shaker.OnShakingEnded += (x) =>
                    {
                        x.enabled = false;
                    };
                }
                else if (incomingMove.moveType == MoveType.Unique)
                {
                    if (incomingMove.knockback > 0)
                    {
                        hitPlayer.Knockback(incomingMove.knockback);
                    }
                }
            }

        }

        if (incomingMove.moveType == MoveType.Unique)
        {
            PlayParryShake();
        }

    }

    public void ImpactLines(Transform t)
    {
        ParticleSystem lines = Instantiate(impactLines).GetComponent<ParticleSystem>();
        lines.transform.position = t.position;
        lines.Play();
    }

    public void BigRing(Transform t)
    {
        ParticleSystem ring = Instantiate(hitEffectRing).GetComponent<ParticleSystem>();
        ring.transform.position = t.position;
        ring.Play();
    }

    public void ParryReaction(ParryType parryType)
    {
        EitherParryShake(parryType);
        ParryPostEffects(parryType);
    }

    public void ParryPostEffects(ParryType type)
    {
        postProcessingVolume.profile.TryGet(out ColorAdjustments colorAdjustments);
        colorAdjustments.postExposure.overrideState = true;
        colorAdjustments.contrast.overrideState = true;

        float bufferTime = 0.02f;
        float cooloffTime = 0.4f;

        float postExposureTarget = type == ParryType.Normal ? parryPostExsposure : parryPostExsposure * perfectParryMultiplier;
        float contrastTarget = type == ParryType.Normal ? parryContrast : parryContrast * perfectParryMultiplier;

        LeanTween.value(0f, postExposureTarget, bufferTime).setOnUpdate((float val) =>
        {
            colorAdjustments.postExposure.value = val;
        });

        LeanTween.value(0f, contrastTarget, bufferTime).setOnUpdate((float val) =>
        {
            colorAdjustments.contrast.value = val;
        }).setOnComplete(() =>
        {
            effectTimer.RunTimer(PARRY_LENGTH / 2, () =>
            {
                LeanTween.value(colorAdjustments.postExposure.value, 0f, cooloffTime).setOnUpdate((float val) =>
                {
                    colorAdjustments.postExposure.value = val;
                });

                LeanTween.value(colorAdjustments.contrast.value, 0f, cooloffTime).setOnUpdate((float val) =>
                {
                    colorAdjustments.contrast.value = val;
                });
            });
        });
    }
}
