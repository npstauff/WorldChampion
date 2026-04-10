using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatDisplay : MonoBehaviour
{
    public Image image;
    public TMP_Text cname, dmg, parries, dodges;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SetDetails(ChampionBase champ)
    {
        image.sprite = champ.championData.flag;
        cname.text = champ.championData.championName;
        dmg.text = "Damage Taken: " + champ.damageTaken;
        parries.text = "Parries: " + champ.numParries;
        dodges.text = "Dodges: " + champ.numDodges;
    }
}
