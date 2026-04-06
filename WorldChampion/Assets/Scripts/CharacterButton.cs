using UnityEngine;
using UnityEngine.UI;

public class CharacterButton : MonoBehaviour
{
    public CharacterInfoView CharacterInfo;
    public Image charImg;
    public ChampionData data;

    public Image outline;

    private void Update()
    {
        if (data != null)
        {
            outline.sprite = data.flag;
        }
    }

    public void Selected()
    {
        CharacterInfo.SelectChampion(data);
    }
}
