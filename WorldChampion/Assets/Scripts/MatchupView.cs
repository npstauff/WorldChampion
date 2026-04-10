using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatchupView : MonoBehaviour
{
    public static MatchupView Instance { get; private set; }

    public Image charImg, flagImg;
    public TMP_Text charName, dialouge;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
        }
        Instance = this;
    }

    public void SetDetails(Matchup matchup, bool isPlayer1)
    {
        Matchup.MatchupVoiceline line = isPlayer1 ? matchup.player1 : matchup.player2;
        ChampionData champion = line.data;
        charImg.sprite = line.data.image;
        flagImg.sprite = line.data.flag;
        charName.text = line.data.championName;
        dialouge.text = line.textSpoken;
    }
}
