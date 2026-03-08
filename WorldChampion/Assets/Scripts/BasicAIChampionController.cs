using UnityEngine;

public class BasicAIChampionController : MonoBehaviour
{
    ChampionBase champion;
    public bool isActive = true;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        champion = GetComponent<ChampionBase>();   
    }

    // Update is called once per frame
    void Update()
    {
        if(champion.Opponent(out ChampionBase opponent) && isActive)
        {
            champion.OnMovePerformed(MoveType.Heavy);
        }
    }
}
