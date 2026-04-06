using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CharacterInfoView : MonoBehaviour
{
    public Image characterImage;
    public Image flag;
    public TMP_Text charName, charClass;
    public GameObject joinPrompt;
    public GameObject selectionGrid;
    public GameObject readyBtn;
    public GameObject readyText;
    public GameObject cancelBtn;

    public GameObject gridBtnPrefab;
    [HideInInspector]
    public CharacterSelector selector;

    AudioSource src;

    public AudioClip selectSound;
    public AudioClip readyUp;
    public AudioClip cancel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        src = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void InitGrid(ChampionData[] data)
    {
        foreach (Transform t in selectionGrid.transform)
        {
            if (t.GetComponent<CharacterButton>() != null)
                Destroy(t.gameObject);
        }
        foreach (ChampionData d in data)
        {
            GameObject btn = Instantiate(gridBtnPrefab, selectionGrid.transform);
            CharacterButton charBtn = btn.GetComponent<CharacterButton>();

            charBtn.data = d;
            charBtn.CharacterInfo = this;
            charBtn.charImg.sprite = d.image;
        }

    }

    public void SelectChampion(ChampionData champion)
    {
        readyBtn.SetActive(true);
        charName.text = champion.championName;
        charClass.text = champion.championClass.ToString();
        flag.sprite = champion.flag;

        characterImage.GetComponent<Animator>().SetTrigger("OnChange");

        characterImage.sprite = champion.image;

        GameObject g = Instantiate(characterImage.gameObject, characterImage.transform.parent);
        g.transform.SetAsFirstSibling();
        g.transform.position = characterImage.transform.position;
        Destroy(g.transform.GetChild(0).gameObject);

        LeanTween.value(1, 0, 0.4f).setOnUpdate((float x) =>
        {
            g.GetComponent<Image>().color = new Color(1, 1, 1, x);
        });
        LeanTween.scale(g, new Vector3(1.2f, 1.2f, 1.2f), 0.4f).setOnComplete(() =>
        {
            Destroy(g);
        });
        src.PlayOneShot(selectSound);
        ChampionDataSaver.Instance.SavePlayerData(selector.input, champion);
    }

    public void ReadyUp(bool ready)
    {
        readyBtn.gameObject.SetActive(!ready);
        readyText.gameObject.SetActive(ready);
        selector.isReady = ready;
        if (ready)
        {
            src.PlayOneShot(readyUp);
            selector.eventSystem.SetSelectedGameObject(cancelBtn);
            readyText.GetComponent<Animator>().Play("FlashReadyPrompt");
        }
        else
        {
            src.PlayOneShot(cancel);
            selector.eventSystem.SetSelectedGameObject(selectionGrid.transform.GetChild(0).gameObject);
            FindFirstObjectByType<PlayerJoinHandler>().countdown.SetActive(false);
        }
    }
}
