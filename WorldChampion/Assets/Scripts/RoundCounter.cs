using UnityEngine;

public class RoundCounter : MonoBehaviour
{
    public GameObject dot;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < PlayerManager.Instance.totalRounds; i++)
        {
            Instantiate(dot, transform);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
