using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    public PlayerInfoView[] playerInfoViews;

    public bool playersExistOnStart;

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
        if (playersExistOnStart)
        {
            FindPlayers();
        }
        else
        {
            UseDataSaver();
        }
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
