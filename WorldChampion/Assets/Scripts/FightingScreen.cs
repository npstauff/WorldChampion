using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FightingScreen : MonoBehaviour
{
    public Image[] charImg, flag;
    public TMP_Text[] name;

    public AudioClip[] sounds;
    private int currentSound = 0;

    public void InitVisuals(ChampionDataSaver.PlayerInputData[] champs)
    {
        for (int i = 0; i < champs.Length; i++)
        {
            ChampionData champData = champs[i].championPrefab.GetComponent<ChampionBase>().championData;
            charImg[i].sprite = champData.image;
            flag[i].sprite = champData.flag;
            name[i].text = champData.championName;
        }

        GetComponent<Animator>().SetTrigger("Show");
    }

    public void LoadNext()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void PlaySound()
    {
        if (currentSound < sounds.Length)
        {
            GetComponent<AudioSource>().PlayOneShot(sounds[currentSound]);
            currentSound++;
        }
    }
}
