using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public enum GameState
{
    Starting,
    Paused,
    Playing,
    Over
}

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    public PlayerInfoView[] playerInfoViews;

    public bool playersExistOnStart;

    public Matchup[] matchupPairs;

    public AudioSource matchupPlayer;

    public bool doMatchups = true;
    public bool doCountdown = true;

    public ChampionBase winner, loser;

    public int totalRounds = 3;

    [ReadOnly]
    public GameState gameState = GameState.Starting;

    public int roundTimeSeconds = 300;

    ActionTimer Timer
    {
        get
        {
            return GetComponent<ActionTimer>();
        }
    }

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
    }

    [ReadOnly]
    public List<ChampionBase> players = new List<ChampionBase>();
    public Transform[] spawnPoints;

    private void Start()
    {
        CrowdManager.Instance.ContinualExcitement(0.9f);
        if (ChampionDataSaver.Instance == null)
        {
            FindPlayers();
        }
        else
        {
            UseDataSaver();
        }

    }

    public void StartGame()
    {
        CheckMatchup();
    }

    public void UseDataSaver()
    {
        foreach (ChampionDataSaver.PlayerInputData data in ChampionDataSaver.Instance.players)
        {
            PlayerInput player = PlayerInput.Instantiate(data.championPrefab, data.playerIndex, data.controlScheme, -1, data.devices);
            OnPlayerJoined(player);
        }
    }

    public void FindPlayers()
    {
        ChampionBase[] champions = FindObjectsByType<ChampionBase>(FindObjectsSortMode.InstanceID);
        if (champions.Length != spawnPoints.Length)
        {
            Debug.LogError("Number of champions in scene does not match number of spawn points!");
        }
        else
        {
            AddPlayer(champions[0]);
            AddPlayer(champions[1]);
        }
    }


    public void OnPlayerJoined(PlayerInput playerInput)
    {
        Debug.Log("Player Joined: " + playerInput.gameObject.name);
        ChampionBase champion = playerInput.gameObject.GetComponent<ChampionBase>();
        AddPlayer(champion);
    }

    public void AddPlayer(ChampionBase champion)
    {
        players.Add(champion);
        champion.transform.position = spawnPoints[players.Count - 1].position;
        SetPlayerInfo();
        if (players.Count > 1)
        {
            champion.Invert();

        }
    }

    public void CheckMatchup()
    {
        foreach (Matchup pair in matchupPairs)
        {
            ChampionData[] pdata = new ChampionData[] { pair.player1.data, pair.player2.data };
            ChampionData[] curdata = new ChampionData[] { players[0].championData, players[1].championData };
            bool haveEqual = Enumerable.SequenceEqual(curdata.OrderBy(t => t.championName), pdata.OrderBy(t => t.championName));
            if (haveEqual && doMatchups)
            {
                PlayMatchup(pair);
                return;
            }
        }
        BeginCountdown();
    }

    public void ActivatePlayers()
    {
        gameState = GameState.Playing;
        CrowdManager.Instance.DecayExcitement();
        foreach (var p in players)
        {
            var control = p.GetComponent<PlayerControl>();
            if (control != null)
            {
                control.active = true;
            }
        }
    }

    public void DeactivatePlayers()
    {
        foreach (var p in players)
        {
            var control = p.GetComponent<PlayerControl>();
            if (control != null)
            {
                control.active = false;
            }
        }
    }

    public void EndMatch(ChampionBase winner)
    {
        gameState = GameState.Over;
        this.winner = winner;
        this.loser = winner.PlayerIndex == 0 ? players[1] : players[0];
        DeactivatePlayers();
        CrowdManager.Instance.ContinualExcitement(1f);
        winner.roundsWon++;

        if (winner.roundsWon == totalRounds)
        {
            Timer.RunTimer(4f, () =>
            {
                UiManager.I.ShowWinScreen();
            });
        }
        else
        {
            Timer.RunTimer(4f, () =>
            {
                NewRound();
            });
        }
        //UiManager.I.EndMatch(players[0].championData, players[1].championData);
    }

    public void NewRound()
    {
        gameState = GameState.Starting;
        UiManager.I.elapsedTime = 0;
        for (int i = 0; i < players.Count; i++)
        {
            players[i].transform.position = spawnPoints[i].position;
            players[i].ResetEndRound();
            BeginCountdown();
        }
    }

    public void PlayMatchup(Matchup pair)
    {
        ChampionBase first = players.Where((p) =>
        {
            return pair.player1.data == p.championData;
        }).ToList()[0];
        ChampionBase second = players[first.PlayerIndex == 0 ? 1 : 0];
        UiManager.I.matchupView.gameObject.SetActive(true);
        UiManager.I.matchupView.SetDetails(pair, true);
        CameraManager.I.SetTargets(first);
        Timer.RunTimer(0.5f, () =>
        {
            AudioClip clip = pair.player1.line;
            matchupPlayer.PlayOneShot(clip);
            Timer.RunTimer(clip.length + 0.2f, () =>
            {

                UiManager.I.matchupView.SetDetails(pair, false);
                CameraManager.I.SetTargets(second);
                Timer.RunTimer(0.5f, () =>
                {
                    AudioClip clip = pair.player2.line;
                    matchupPlayer.PlayOneShot(clip);
                    Timer.RunTimer(clip.length + 0.2f, () =>
                    {
                        UiManager.I.matchupView.gameObject.SetActive(false);
                        CameraManager.I.SetTargets();
                        BeginCountdown();
                    });
                });
            });
        });
    }

    public void BeginCountdown()
    {
        if (!doCountdown)
        {
            ActivatePlayers();
            return;
        }
        UiManager.I.countdown.SetActive(true);
    }

    [NaughtyAttributes.Button("Reset (Debug)")]
    public void ReloadScene()
    {
        Time.timeScale = 1f;
        LeanTween.cancelAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SetPlayerInfo()
    {
        int numPlayer = players.Count - 1;
        playerInfoViews[numPlayer].Init(numPlayer == 0, players[numPlayer]);
    }
}
