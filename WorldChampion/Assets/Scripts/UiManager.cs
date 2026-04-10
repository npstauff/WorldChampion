using UnityEngine;

public class UiManager : MonoBehaviour
{
    public static UiManager I;

    public GameObject[] elementsActiveOnStart;
    public GameObject[] elementsInactiveOnStart;

    public MatchupView matchupView;
    public GameObject countdown;

    public WinScreen winScreen;

    private void Awake()
    {
        if (I != null)
        {
            Destroy(I);
        }
        I = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (GameObject element in elementsActiveOnStart)
        {
            element.SetActive(true);
        }
        foreach (GameObject element in elementsInactiveOnStart)
        {
            element.SetActive(false);
        }
    }

    public void StartGame()
    {
        PlayerManager.Instance.StartGame();
    }

    public void ShowWinScreen()
    {
        winScreen.gameObject.SetActive(true);
        winScreen.SetWinScreen(PlayerManager.Instance.winner.championData, PlayerManager.Instance.loser.championData);
    }
    public void CountdownFinished()
    {

        PlayerManager.Instance.ActivatePlayers();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
