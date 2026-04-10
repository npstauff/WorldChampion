using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Moveset", menuName = "Scriptable Objects/Moveset")]
public class Moveset : ScriptableObject
{
    public List<MoveData> openers = new List<MoveData>();
    public MoveData parryCounter, dodgeCounter;

    public MoveData GetMove(MoveType moveType)
    {
        return openers.Find(move => move.moveType == moveType);
    }

    public List<MoveData> GetAllMoves()
    {
        List<MoveData> moves = new List<MoveData>();

        foreach (var move in openers)
        {
            AddMoves(move, moves);
        }

        AddMoves(parryCounter, moves);
        AddMoves(dodgeCounter, moves);

        return moves.Distinct().ToList();
    }

    public void AddMoves(MoveData move, List<MoveData> moves)
    {
        moves.Add(move);
        foreach (var item in move.followUpOptions)
        {
            if (!moves.Contains(item))
            {
                AddMoves(item, moves);
            }
        }
    }
}
