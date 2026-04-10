using UnityEngine;
using UnityEngine.SceneManagement;

public class StatScreen : MonoBehaviour
{
    public StatDisplay winner, loser;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        winner.SetDetails(PlayerManager.Instance.winner);
        loser.SetDetails(PlayerManager.Instance.loser);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Rematch()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ChooseNew()
    {
        SceneManager.LoadScene("Character Selection");
    }
}
