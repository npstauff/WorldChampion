using UnityEngine;
using UnityEngine.UI;

public class ChampionModelReferencer : MonoBehaviour
{
    public PlayerEffectManager effectManager;
    public ParticleSystem parryEffectLeft, parryEffectRight;
    public GameObject hitEffectLeft, hitEffectRight;
    public Animator animator;
    public SkinnedMeshRenderer skinnedMeshRenderer;
    public Slider debugTimingSlider, parryDebugTimingSlider, perfectParryDebugTimingSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
