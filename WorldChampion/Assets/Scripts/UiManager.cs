using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager I;

    public GameObject[] elementsActiveOnStart;
    public GameObject[] elementsInactiveOnStart;

    public MatchupView matchupView;
    public MovesetView movesetView;
    public GameObject countdown;

    public WinScreen winScreen;

    public RoundCounter[] roundCounters;
    public Sprite roundCounterFilled, roundCounterUnfilled;
    public Color roundWon, roundEmpty;

    public GameObject pauseMenu, resumeBtn;
    public Image charFg, charBg;

    [HideInInspector]
    public float elapsedTime = 0f;

    public TMP_Text timerText;

    private void Awake()
    {
        if (I != null)
        {
            Destroy(I);
        }
        I = this;
    }

    public EventSystem UIEvent => FindObjectOfType<EventSystem>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject element in elementsActiveOnStart)
        {
            element.SetActive(true);
        }
        foreach (GameObject element in elementsInactiveOnStart)
        {
            element.SetActive(false);
        }
    }



    public void StartGame()
    {
        PlayerManager.Instance.StartGame();
    }

    public void ShowWinScreen()
    {
        winScreen.gameObject.SetActive(true);
        winScreen.SetWinScreen(PlayerManager.Instance.winner.championData, PlayerManager.Instance.loser.championData);
    }
    public void CountdownFinished()
    {

        PlayerManager.Instance.ActivatePlayers();
    }

    public void PauseGame()
    {
        PlayerManager.Instance.DeactivatePlayers();
        PlayerManager.Instance.gameState = GameState.Paused;
        Time.timeScale = 0f;
        ActionTimer.ActionTimerTimeScale = 0f;

        pauseMenu.SetActive(true);

        FindObjectOfType<EventSystem>().SetSelectedGameObject(resumeBtn);
        charFg.sprite = PlayerManager.Instance.players[0].championData.image;
        charBg.sprite = PlayerManager.Instance.players[1].championData.image;

        foreach (AudioSource src in FindObjectsOfType<AudioSource>())
        {
            AudioLowPassFilter filter;

            if (src.GetComponent<AudioLowPassFilter>() == null)
            {
                filter = src.AddComponent<AudioLowPassFilter>();
            }
            else
            {
                filter = src.GetComponent<AudioLowPassFilter>();
            }

            filter.cutoffFrequency = 850f;
        }
    }

    public void ToggleMovesetView(bool on)
    {
        movesetView.gameObject.SetActive(on);

        if (on)
        {
            UIEvent.SetSelectedGameObject(movesetView.backBtn);
        }
        else
        {
            UIEvent.SetSelectedGameObject(resumeBtn);
        }
    }

    public void ResumeGame()
    {
        PlayerManager.Instance.ActivatePlayers();
        Time.timeScale = 1f;
        ActionTimer.ActionTimerTimeScale = 1f;
        pauseMenu.SetActive(false);

        foreach (AudioSource src in FindObjectsOfType<AudioSource>())
        {
            AudioLowPassFilter filter;

            if (src.GetComponent<AudioLowPassFilter>() == null)
            {
                filter = src.AddComponent<AudioLowPassFilter>();
            }
            else
            {
                filter = src.GetComponent<AudioLowPassFilter>();
            }

            filter.cutoffFrequency = 22000f;
        }
        ToggleMovesetView(false);
    }

    public void TogglePaused()
    {
        if (PlayerManager.Instance.gameState == GameState.Paused)
        {
            ResumeGame();
        }
        else if (PlayerManager.Instance.gameState == GameState.Playing)
        {
            PauseGame();
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < roundCounters.Length; i++)
        {
            for (int j = 0; j < PlayerManager.Instance.totalRounds; j++)
            {
                bool won = j <= PlayerManager.Instance.players[i].roundsWon - 1;
                Image roundCounterImage = roundCounters[i].transform.GetChild(j).GetComponent<Image>();
                roundCounterImage.sprite = won ? roundCounterFilled : roundCounterUnfilled;
                roundCounterImage.color = won ? roundWon : roundEmpty;
            }
        }

        if (PlayerManager.Instance.gameState == GameState.Playing)
        {
            elapsedTime += Time.deltaTime;
        }

        float timeLeft = PlayerManager.Instance.roundTimeSeconds - elapsedTime;
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        if (timeLeft <= 0f)
        {
            ChampionBase playerWithMostHealth = PlayerManager.Instance.players.OrderByDescending((player) =>
            {
                return player.currentHealth;
            }).First();

            if (PlayerManager.Instance.gameState == GameState.Playing)
            {
                PlayerManager.Instance.EndMatch(playerWithMostHealth);
            }
        }
    }
}
