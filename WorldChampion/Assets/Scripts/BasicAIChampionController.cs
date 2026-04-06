using System.Linq;
using UnityEngine;

public enum BasicAIBehavior
{
    Attack,
    Parry,
    Dodge
}

public class BasicAIChampionController : MonoBehaviour
{
    ChampionBase champion;
    public bool isActive = true;

    public MoveType[] moves;

    public BasicAIBehavior behavior;

    public bool perfectTimingOnDefensive = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        champion = GetComponent<ChampionBase>();
    }

    // Update is called once per frame
    void Update()
    {
        if (champion.Opponent(out ChampionBase opponent) && isActive)
        {
            switch (behavior)
            {
                case BasicAIBehavior.Attack:
                    DoAttack();
                    break;
                case BasicAIBehavior.Parry:
                    if (champion.currentState == ChampionState.Idle || champion.currentState == ChampionState.Recovery)
                        DoParry(opponent);
                    break;
                case BasicAIBehavior.Dodge:
                    Dodge(opponent);
                    break;
            }

        }
    }

    public void Dodge(ChampionBase opponent)
    {
        if (opponent.currentState == ChampionState.Attacking && champion.currentState != ChampionState.Dodge)
        {
            int timing = perfectTimingOnDefensive ? champion.championData.perfectDodgeWindow : champion.championData.dodgeWindow;

            if (opponent.MSTimeUntilActionCompletes() <= timing)
            {
                Debug.Log($"Dodging: {opponent.MSTimeUntilActionCompletes()}");
                champion.OnDodgePerformed();
            }
        }
    }

    public void DoParry(ChampionBase opponent)
    {
        if (opponent.currentState == ChampionState.Attacking && opponent.CurrentAttackIsParryable)
        {
            int timing = perfectTimingOnDefensive ? champion.championData.perfectParryWindow : champion.championData.parryWindow;

            if (opponent.MSTimeUntilActionCompletes() <= timing)
            {
                champion.PerformMove(champion.GetMove(opponent.CurrentMove.moveType), perfectTimingOnDefensive ? ParryType.Perfect : ParryType.Normal);
            }
        }
    }

    public void DoAttack()
    {
        MoveType[] availableMoveTypes = champion.AvailableMoves.Select(m => m.moveType).ToArray();

        MoveType[] options = availableMoveTypes.Intersect(moves).ToArray();

        if (options.Length == 0)
        {
            return;
        }
        MoveType moveToPerform = options[Random.Range(0, moves.Length)];

        CompleteAttack(moveToPerform);
    }

    public void CompleteAttack(MoveType moveToPerform)
    {
        if (champion.currentState == ChampionState.Idle || champion.currentState == ChampionState.Recovery)
        {
            if (champion.AvailableMoves.Where(m => m.moveType == moveToPerform).Count() > 0)
            {
                champion.OnMovePerformed(moveToPerform);
            }
        }
    }
}
