using System.Collections.Generic;
using UnityEngine;

public class PlayerGlowManager : MonoBehaviour
{
    public SkinnedMeshRenderer skinnedMeshRenderer;
    public Renderer particleRenderer;
    public ParticleSystem glowParticles;
    public int materialIndex = 1;

    public float fadeTime = 0.1f;

    MaterialPropertyBlock mpb;
    MaterialPropertyBlock pMbp;

    private static readonly int HeadGlow = Shader.PropertyToID("_HeadGlow");
    private static readonly int ArmGlow = Shader.PropertyToID("_ArmGlow");
    private static readonly int LegGlow = Shader.PropertyToID("_LegGlow");
    private static readonly int GlowColor = Shader.PropertyToID("_GlowColor");

    Dictionary<int, int> tweens = new Dictionary<int, int>();

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        pMbp = new MaterialPropertyBlock();
    }

    public void Apply()
    {
        skinnedMeshRenderer.SetPropertyBlock(mpb, materialIndex);
        particleRenderer.SetPropertyBlock(pMbp);
    }

    public void ClearGlow()
    {
        mpb.Clear();
        glowParticles.Stop();
        CancelAllTweens();
        SetProperty(HeadGlow, 0f);
        SetProperty(ArmGlow, 0f);
        SetProperty(LegGlow, 0f);
    }

    public void CancelAllTweens()
    {
        foreach (int t in tweens.Values)
        {
            LeanTween.cancel(t);
        }
    }

    public void SetProperty(int prop, float target)
    {
        if (tweens.ContainsKey(prop))
        {
            LeanTween.cancel(tweens[prop]);
        }
        tweens[prop] = LeanTween.value(mpb.GetFloat(prop), target, fadeTime).setOnUpdate((float x) =>
                {
                    mpb.SetFloat(prop, x);
                    pMbp.SetFloat(prop, x);
                    Apply();
                }).setOnComplete(() =>
                {
                    tweens.Remove(prop);
                }).id;
    }

    public void SetGlow(float head, float arm, float leg, Color glowColor)
    {
        if (head > 0f || arm > 0f || leg > 0f)
        {
            mpb.SetColor(GlowColor, glowColor);
            pMbp.SetColor(GlowColor, glowColor);
            Apply();
            glowParticles.Play();
            SetProperty(HeadGlow, head);
            SetProperty(ArmGlow, arm);
            SetProperty(LegGlow, leg);
        }
    }
}
