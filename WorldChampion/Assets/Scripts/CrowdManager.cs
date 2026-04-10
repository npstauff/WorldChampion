
using System.Collections.Generic;
using UnityEngine;

public enum CrowdLevel
{
    Minimal,
    Low,
    Medium,
    High,
    Maximum
}

public class CrowdManager : MonoBehaviour
{
    public static CrowdManager Instance;
    public List<Bleacher> bleachers;

    public AudioSource clapL, clapH, cheerLayer;

    public float smoothApplauseSpeed = 2f;

    float currentClapIntensity;

    public float cheerOverallVolume = 0.5f;

    public float AverageCrowdIntensity
    {
        get
        {
            Patron[] patrons = FindObjectsByType<Patron>(FindObjectsSortMode.None);

            float total = 0;
            foreach (Patron patron in patrons)
            {
                total += patron.excitementLevel;
            }
            return total / patrons.Length;
        }
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
        }
        Instance = this;
    }

    private void Update()
    {
        currentClapIntensity = Mathf.MoveTowards(currentClapIntensity, AverageCrowdIntensity, Time.deltaTime * smoothApplauseSpeed);

        UpdateVolumes(currentClapIntensity);
    }

    void UpdateVolumes(float t)
    {
        // Light clap: fades in early, fades out mid
        float lightT = Mathf.InverseLerp(0.1f, 0.5f, t);
        float lightFadeOut = 1f - Mathf.InverseLerp(0.5f, 0.9f, t);
        clapL.volume = Mathf.SmoothStep(0f, 1f, lightT) * lightFadeOut * cheerOverallVolume;

        // Heavy clap: mid range
        float heavyT = Mathf.InverseLerp(0.3f, 0.8f, t);
        clapH.volume = Mathf.SmoothStep(0f, 1f, heavyT) * cheerOverallVolume;

        // Cheer: only near the top
        float cheerT = Mathf.InverseLerp(0.7f, 1f, t);
        cheerLayer.volume = Mathf.SmoothStep(0f, 1f, cheerT) * cheerOverallVolume;
    }

    public float Percentage(CrowdLevel level)
    {
        return 0.1f + (0.2f * (int)level);
    }

    public float ExcitementAmt(CrowdLevel level)
    {
        return 0.7f + (0.07f * (int)level);
    }

    public void ContinualExcitement(CrowdLevel level)
    {
        ContinualExcitement(ExcitementAmt(level));
    }

    public void ContinualExcitement(float level, int playerIndex = -1)
    {
        foreach (Bleacher b in bleachers)
        {
            b.SetExcitementLevel(level, playerIndex);
            b.SetDecay(0f);
        }
    }

    public void DecayExcitement(float decay = 0.2f)
    {
        foreach (Bleacher b in bleachers)
        {
            b.SetDecay(decay);
        }
    }

    public void CrowdExcitement(CrowdLevel level, int benefitsPlayer, bool resetDecay = true)
    {

        Bleacher[] bleachers = FindObjectsOfType<Bleacher>();
        foreach (Bleacher b in bleachers)
        {
            if (resetDecay)
            {
                b.SetDecay(0.2f);
            }
            b.SetExcitementLevel(Percentage(level), ExcitementAmt(level), benefitsPlayer);
        }
    }
}
