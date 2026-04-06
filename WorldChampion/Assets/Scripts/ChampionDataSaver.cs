using NaughtyAttributes;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class ChampionDataSaver : MonoBehaviour
{
    public static ChampionDataSaver Instance;
    [ReadOnly]
    public List<PlayerInputData> players = new();

    [Serializable]
    public class PlayerInputData
    {
        public int playerIndex;
        public string controlScheme;
        public InputDevice[] devices;
        public GameObject championPrefab;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SavePlayerData(PlayerInput input, ChampionData data)
    {
        PlayerInputData inputData = new PlayerInputData
        {
            playerIndex = input.playerIndex,
            controlScheme = input.currentControlScheme,
            devices = input.devices.ToArray(),
            championPrefab = data.prefab
        };

        var existingPlayerData = players.Find(p => p.playerIndex == inputData.playerIndex);

        if (existingPlayerData == null)
        {
            players.Add(inputData);

        }
        else
        {
            existingPlayerData.playerIndex = inputData.playerIndex;
            existingPlayerData.controlScheme = inputData.controlScheme;
            existingPlayerData.devices = inputData.devices;
            existingPlayerData.championPrefab = inputData.championPrefab;
        }
    }
}
