using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinScreen : MonoBehaviour
{
    public Image loserChar, winnerChar, winnerFlag, loserFlag;
    public TMP_Text winnerName, loserName;

    public void SetWinScreen(ChampionData winner, ChampionData loser)
    {
        this.winnerChar.sprite = winner.image;
        this.loserChar.sprite = loser.image;
        this.winnerFlag.sprite = winner.flag;
        this.loserFlag.sprite = loser.flag;
        this.winnerName.text = winner.championName + " Wins!";
        this.loserName.text = loser.championName + " Lost!";
    }
}
