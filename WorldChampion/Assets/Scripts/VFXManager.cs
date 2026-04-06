using FirstGearGames.SmoothCameraShaker;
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
    public GameObject hitEffect;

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

    public void PlayHitEffect(Transform t)
    {
        GameObject hitEffect = Instantiate(this.hitEffect);
        hitEffect.transform.position = t.position;

        ParticleSystem ps = hitEffect.GetComponent<ParticleSystem>();
        VisualEffect effect = ps.transform.Find("Shockwave").GetComponent<VisualEffect>();

        ps.Play();
        effect.Play();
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
