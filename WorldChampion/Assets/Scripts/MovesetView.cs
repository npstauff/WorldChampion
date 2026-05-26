
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MovesetView : MonoBehaviour
{
    public Transform moveList;
    public GameObject moveButton;
    public Image champIcon;
    public TMP_Text champName;
    public TMP_Text moveName, moveDamage, moveTime, moveStaminaCost, moveDescription;

    public GameObject hyperarmor, bash, undodge, stancebreak, backBtn;

    List<MoveData> moves = new List<MoveData>();

    public TMP_Text championOne, championTwo;

    private void OnEnable()
    {
        SetChampion(PlayerManager.Instance.players[0]);
        championOne.text = PlayerManager.Instance.players[0].championData.championName;
        championTwo.text = PlayerManager.Instance.players[1].championData.championName;
    }

    public void SetChampion(int player)
    {
        SetChampion(PlayerManager.Instance.players[player]);
    }

    public void SetChampion(ChampionBase champion)
    {
        champIcon.sprite = champion.championData.image;
        champName.text = champion.championData.championName;
        PopulateMoves(champion.championData.moveset);
    }

    public void PopulateMoves(Moveset moveset)
    {

        moves.Clear();
        // Clear existing move buttons
        foreach (Transform child in moveList)
        {
            Destroy(child.gameObject);
        }
        // Create new move buttons
        for (int i = 0; i < moveset.GetAllMoves().Count; i++)
        {
            int index = i;
            MoveData move = moveset.GetAllMoves()[i];
            GameObject buttonObj = Instantiate(moveButton, moveList);
            MoveButton button = buttonObj.GetComponent<MoveButton>();
            button.moveNameText.text = move.moveName;
            moves.Add(move);
            button.GetComponent<Button>().onClick.AddListener(() => SelectMove(index));
            // Set other button properties as needed
        }

        SelectMove(0);
    }

    public void SelectMove(int move)
    {
        Debug.Log($"move: {move}, ct: {moves.Count}");
        MoveData selectedMove = moves[move];

        moveName.text = selectedMove.moveName;
        moveDamage.text = $"Damage: {selectedMove.damage}";
        moveStaminaCost.text = $"Stamina Cost: {selectedMove.staminaCost}";
        moveTime.text = $"Move Time: {selectedMove.timeToComplete} ms";
        moveDescription.text = selectedMove.moveDescription;

        hyperarmor.SetActive(selectedMove.properties.Contains(MoveProperty.Hyperarmor));
        undodge.SetActive(selectedMove.properties.Contains(MoveProperty.Undodgeable));
        stancebreak.SetActive(selectedMove.isStanceBreak);
        bash.SetActive(selectedMove.moveType == MoveType.Unique);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
