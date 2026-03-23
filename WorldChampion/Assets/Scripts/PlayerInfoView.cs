using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ViewMode
{
    Normal,
    Debug
}

public class PlayerInfoView : MonoBehaviour
{
    public HorizontalLayoutGroup lowerLayout;

    public Slider health, healthBg, stamina;

    public Image championPic, championMaskedPic;
    public GameObject debugView;

    public TMP_Text stateText;

    public bool isPlayer1;
    public ChampionBase champion;

    public bool initOnStart;

    public float lerpSpeed;
    public float lerpSpeedBgMult;

    public ViewMode mode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (initOnStart && champion != null)
        {
            Init(isPlayer1, champion);
        }
    }

    [Button("Swap Direction")]
    public void Init()
    {
        Init(!isPlayer1, champion);
    }

    public void Init(bool isPlayer1, ChampionBase champion)
    {
        this.isPlayer1 = isPlayer1;
        this.champion = champion;

        InitSliders();
    }

    public void InitSliders()
    {

        if (champion != null)
        {

            health.maxValue = champion.championData.health;
            healthBg.maxValue = champion.championData.health;
            stamina.maxValue = champion.championData.stamina;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (champion != null)
        {
            health.maxValue = champion.championData.health;
            healthBg.maxValue = champion.championData.health;
            stamina.maxValue = champion.championData.stamina;

            health.value = champion.currentHealth;
            healthBg.value = Mathf.Lerp(healthBg.value, champion.currentHealth, Time.deltaTime * lerpSpeed);
            stamina.value = champion.currentStamina;
            stateText.text = champion.currentState.ToString();

            debugView.SetActive(mode == ViewMode.Debug);
            championPic.sprite = champion.championData.image;
            championMaskedPic.sprite = champion.championData.image;
        }
    }
}
