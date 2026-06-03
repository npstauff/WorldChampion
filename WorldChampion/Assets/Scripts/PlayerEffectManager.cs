using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerEffectManager : MonoBehaviour
{
    public SkinnedMeshRenderer skinnedMeshRenderer;
    public Renderer particleRenderer;
    public ParticleSystem glowParticles;
    public Material deathGlow;
    public int materialIndex = 1;

    public int hyperArmorIndex = 2;
    public int flashIndex;

    public float fadeTime = 0.1f;

    public float hyperArmorFlashTime = 0.1f;

    public float hyperArmorAlpha = 0.4f;
    public float hyperArmorPulseMultiplier = 2f;

    MaterialPropertyBlock mpb;
    MaterialPropertyBlock pMbp;
    MaterialPropertyBlock hMpb;
    public MaterialPropertyBlock flashPbp;

    private static readonly int HeadGlow = Shader.PropertyToID("_HeadGlow");
    private static readonly int ArmGlow = Shader.PropertyToID("_ArmGlow");
    private static readonly int LegGlow = Shader.PropertyToID("_LegGlow");
    private static readonly int GlowColor = Shader.PropertyToID("_GlowColor");

    private static readonly int AlphaStrength = Shader.PropertyToID("_AlphaStrength");

    private static readonly int FlashAlpha = Shader.PropertyToID("_Flash_Alpha");

    Dictionary<int, int> tweens = new Dictionary<int, int>();

    List<Material> normalMaterials = new List<Material>();

    public GameObject[] trails;

    bool dead = false;

    public AudioClip whoosh;
    public AudioSource audioSource;

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        pMbp = new MaterialPropertyBlock();
        hMpb = new MaterialPropertyBlock();
        flashPbp = new MaterialPropertyBlock();
    }

    public void ToggleTrail(string trailName, bool on)
    {
        foreach (GameObject t in trails)
        {
            if (t.name == trailName)
            {
                t.GetComponent<LineRenderer>().enabled = on;
                break;
            }
        }
    }



    public bool TrailActive(string trailName)
    {
        foreach (GameObject t in trails)
        {
            if (t.name == trailName)
            {
                return t.GetComponent<LineRenderer>().enabled;
            }
        }
        return false;
    }

    public void Apply()
    {
        if (dead) return;
        skinnedMeshRenderer.SetPropertyBlock(mpb, materialIndex);
        skinnedMeshRenderer.SetPropertyBlock(hMpb, hyperArmorIndex);
        skinnedMeshRenderer.SetPropertyBlock(flashPbp, flashIndex);
        particleRenderer.SetPropertyBlock(pMbp);
    }

    public void Die()
    {
        dead = true;
        normalMaterials = skinnedMeshRenderer.materials.ToList();
        skinnedMeshRenderer.materials = new Material[] { deathGlow };
    }

    public void ReturnToNormalMat()
    {
        dead = false;
        skinnedMeshRenderer.materials = normalMaterials.ToArray();
        ClearGlow();
    }

    public void ClearGlow()
    {
        if (dead) return;
        //mpb.Clear();
        //hMpb.Clear();
        glowParticles.Clear();
        glowParticles.Stop();

        //CancelAllTweens();
        SetProperty(HeadGlow, 0f);
        SetProperty(ArmGlow, 0f);
        SetProperty(LegGlow, 0f);
        FadeHyperArmor(false);
    }

    public void Flash()
    {
        LeanTween.value(0, 1f, 0.1f).setOnUpdate((float x) =>
        {
            flashPbp.SetFloat(FlashAlpha, x);
            Apply();
        }).setOnComplete(() =>
        {
            LeanTween.value(1f, 0f, 0.1f).setOnUpdate((float x) =>
            {
                flashPbp.SetFloat(FlashAlpha, x);
                Apply();
            });
        });
    }

    public void FadeHyperArmor(bool on)
    {
        float intensity = on ? hyperArmorAlpha : 0f;
        int prop = AlphaStrength;

        if (tweens.ContainsKey(prop))
        {
            LeanTween.cancel(tweens[prop]);
        }
        tweens[prop] = LeanTween.value(hMpb.GetFloat(prop), intensity, hyperArmorFlashTime).setEase(on ? LeanTweenType.easeOutBack : LeanTweenType.easeOutCubic).setOnUpdate((float x) =>
        {
            hMpb.SetFloat(prop, x);
            Apply();
        }).setOnComplete(() =>
        {
            tweens.Remove(prop);
        }).id;
    }

    public void PulseHyperArmor()
    {
        float intensity = hyperArmorAlpha * hyperArmorPulseMultiplier;
        int prop = AlphaStrength;

        if (tweens.ContainsKey(prop))
        {
            LeanTween.cancel(tweens[prop]);
        }
        tweens[prop] = LeanTween.value(hMpb.GetFloat(prop), intensity, 0.07f).setOnUpdate((float x) =>
        {
            hMpb.SetFloat(prop, x);
            Apply();
        }).setOnComplete(() =>
        {
            LeanTween.value(hMpb.GetFloat(prop), 0f, 0.07f).setOnUpdate((float x) =>
            {
                hMpb.SetFloat(prop, x);
                Apply();
            }).setOnComplete(() =>
            {
                tweens.Remove(prop);
            });
        }).id;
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
            audioSource.PlayOneShot(whoosh, 0.65f);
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
