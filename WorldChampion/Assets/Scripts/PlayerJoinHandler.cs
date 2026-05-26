using NaughtyAttributes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class PlayerJoinHandler : MonoBehaviour
{

    List<CharacterSelector> players = new List<CharacterSelector>();



    public CharacterInfoView[] infoViews;

    public ChampionData[] champions;
    public FightingScreen fightingScreen;
    public GameObject countdown;
    public GameObject[] readyShowcases;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < infoViews.Length; i++)
        {
            infoViews[i].InitGrid(champions);
            infoViews[i].joinPrompt.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (players.Where(p => p.isReady).Count() == players.Count && players.Count > 1)
        {
            StartCountdown();
        }

        for (int i = 0; i < readyShowcases.Length; i++)
        {
            readyShowcases[i].SetActive(players.Count > i && players[i].isReady);
        }
    }

    [Button]
    public void TestAnim()
    {
        fightingScreen.GetComponent<Animator>().SetTrigger("Show");
    }

    public void StartCountdown()
    {
        countdown.SetActive(true);
    }

    public void LoadNextScene()
    {
        fightingScreen.gameObject.SetActive(true);
        fightingScreen.InitVisuals(ChampionDataSaver.Instance.players.ToArray());
    }

    public void OnPlayerJoined(PlayerInput player)
    {
        players.Add(player.gameObject.GetComponent<CharacterSelector>());

        CharacterInfoView view = infoViews[players.Count - 1];
        view.selector = players[players.Count - 1];

        view.joinPrompt.SetActive(false);

        players[players.Count - 1].GetComponent<MultiplayerEventSystem>().playerRoot = view.gameObject;
        player.gameObject.GetComponent<MultiplayerEventSystem>().firstSelectedGameObject = view.selectionGrid.transform.GetChild(0).gameObject;
    }
}
