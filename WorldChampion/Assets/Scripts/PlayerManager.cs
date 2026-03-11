using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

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

        if (players.Count > 1)
        {
            champion.Invert();
        }
    }
}
