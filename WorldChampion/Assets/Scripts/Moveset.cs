using System.Collections.Generic;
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
}
