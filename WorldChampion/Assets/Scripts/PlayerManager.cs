using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    public PlayerInfoView[] playerInfoViews;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
    }

    List<ChampionBase> players = new List<ChampionBase>();
    public Transform[] spawnPoints;

    public void OnPlayerJoined(PlayerInput playerInput)
    {
        ChampionBase champion = playerInput.gameObject.GetComponent<ChampionBase>();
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
