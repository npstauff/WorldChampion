using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VFXManager : MonoBehaviour
{
    public ActionTimer effectTimer;
    public ShakeData parryShake;
    public ShakeData perfectParryShake;

    public Volume postProcessingVolume;

    public int PARRY_LENGTH = 1500;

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

        LeanTween.value(0f, type == ParryType.Normal ? .5f : 1.9f, bufferTime).setOnUpdate((float val) =>
        {
            colorAdjustments.postExposure.value = val;
        });

        LeanTween.value(0f, type == ParryType.Normal ? 10f : 20f, bufferTime).setOnUpdate((float val) =>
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
