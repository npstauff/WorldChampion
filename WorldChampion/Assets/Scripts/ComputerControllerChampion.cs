using NaughtyAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum AIBehavior
{
    Full,
    Attack,
    Parry,
    Dodge
}

public enum AiState
{
    Idle,
    Offense,
    Defense
}

public enum DescisionState
{
    Approach,
    Retreat,
    Attack,
    Parry,
    Dodge,
    Guard,
    None
}

public class ComputerControllerChampion : MonoBehaviour
{
    ChampionBase champion;
    public bool isActive = true;

    public AIBehavior behavior = AIBehavior.Full;

    [ReadOnly]
    public MoveType bestMoveOption;
    [ReadOnly]
    public AiState state = AiState.Idle;
    [ReadOnly]
    public DescisionState descision = DescisionState.None;

    public bool perfectTimingOnDefensive = false;

    MoveData lastUsedMove = null;

    public float riskFactor = 3f;
    [ReadOnly]
    public float currentRisk = 0f;

    bool hasMadeDescision = false;

    public ChampionBase Opponent
    {
        get
        {
            return champion.Opponent(out ChampionBase opponent, true) ? opponent : null;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        champion = GetComponent<ChampionBase>();

        champion.ActionCallbacks.OnResetToIdle.AddListener(() =>
        {
            hasMadeDescision = false;
        });
    }

    // Update is called once per frame
    void Update()
    {
        if (!isActive)
        {
            descision = DescisionState.None;
            champion.SetMovement(Vector2.zero);

        }
        else if (behavior == AIBehavior.Full)
        {
            MakeGeneralDescision();
            if (descision == DescisionState.Retreat || champion.currentState == ChampionState.Idle)
            {
                currentRisk -= Time.deltaTime;
            }

            if (descision != DescisionState.Approach && descision != DescisionState.Retreat)
            {
                champion.SetMovement(Vector2.zero);
            }

            switch (descision)
            {
                case DescisionState.Approach:
                    champion.SetMovement(champion.IsInverted ? Vector2.left : Vector2.right);
                    break;
                case DescisionState.Retreat:
                    champion.SetMovement(champion.IsInverted ? Vector2.right : Vector2.left);
                    break;
                case DescisionState.Attack:
                    champion.OnMovePerformed(bestMoveOption); break;
                case DescisionState.Parry:
                    DoParry(Opponent); break;
                case DescisionState.Dodge:
                    Dodge(Opponent); break;
            }
        }
        else
        {
            if (champion.Opponent(out ChampionBase opp))
            {
                switch (behavior)
                {
                    case AIBehavior.Dodge:
                        Dodge(opp);
                        break;
                    case AIBehavior.Parry:
                        DoParry(opp);
                        break;
                }
            }
        }
    }

    public void MakeGeneralDescision()
    {
        float distanceToOpponent = Vector3.Distance(champion.transform.position, Opponent.transform.position);
        if (distanceToOpponent > champion.range)
        {
            if (state == AiState.Offense || state == AiState.Idle)
            {
                descision = DescisionState.Approach;
            }
            else if (state == AiState.Defense)
            {
                if (currentRisk < riskFactor)
                {
                    descision = DescisionState.Approach;
                }
                else
                {
                    descision = DescisionState.Retreat;
                }
            }
        }
        else if (champion.OutOfStamina)
        {
            descision = DescisionState.Retreat;
        }
        else if (StateWithin(ChampionState.Idle, ChampionState.Recovery) || champion.CanBufferMove)
        {
            CalculateState();
        }
    }

    public bool StateWithin(params ChampionState[] states)
    {
        return states.Contains(champion.currentState);
    }

    public void CalculateState()
    {
        if (hasMadeDescision) return;
        float attackRisk = 0f;
        float defenseRisk = 0f;

        var res = CalculateRiskOfAttackingWithBestMove();

        bool foundLower = false;
        if (res.Count > 0)
        {
            foreach (Tuple<float, MoveType> moveRisk in res)
            {
                if (moveRisk.Item1 > attackRisk && currentRisk + moveRisk.Item1 < riskFactor)
                {
                    foundLower = true;
                    attackRisk = moveRisk.Item1;
                    bestMoveOption = moveRisk.Item2;
                }
            }
            if (!foundLower)
            {
                attackRisk = res.OrderByDescending((x) => x.Item1).First().Item1;
                bestMoveOption = res.OrderByDescending((x) => x.Item1).First().Item2;
            }
        }
        else
        {
            attackRisk = 0f;
        }

        defenseRisk = CalculateRiskOfDefending();
        Debug.Log($"Attack Risk: {attackRisk}, Defense Risk: {defenseRisk}");

        //whichever is lower, we see if the higher one stays below risk factor, if so we do the higher one, if not we do the lower one
        bool enemyAttackWeNot = Opponent.currentState == ChampionState.Attacking && champion.currentState != ChampionState.Attacking;
        if (enemyAttackWeNot && Mathf.Abs(attackRisk) < Mathf.Abs(defenseRisk))
        {
            state = AiState.Defense;
            descision = ChooseDefensiveAction();
            currentRisk += defenseRisk;
            hasMadeDescision = true;
        }
        else if (currentRisk + attackRisk < riskFactor)
        {
            state = AiState.Offense;
            descision = DescisionState.Attack;
            currentRisk += attackRisk;
            if (champion.AvailableMoves.Select(m => m.moveType).Contains(bestMoveOption))
                lastUsedMove = Instantiate(champion.AvailableMoves.Where(m => m.moveType == bestMoveOption).FirstOrDefault());
            hasMadeDescision = true;
        }
        else if (Opponent.currentState != ChampionState.Attacking)
        {
            state = AiState.Defense;
            descision = DescisionState.None;
        }
    }

    public DescisionState ChooseDefensiveAction()
    {
        MoveData incomingMove = Instantiate(Opponent.CurrentMove);
        perfectTimingOnDefensive = UnityEngine.Random.value < 0.5f;
        if (incomingMove.HasProperty(MoveProperty.Undodgeable))
        {
            if (champion.championData.hasFullGuard)
            {
                return UnityEngine.Random.Range(0, 2) == 0 ? DescisionState.Parry : DescisionState.Guard;
            }
            else
            {
                return DescisionState.Parry;
            }
        }
        else
        {
            if (incomingMove.moveType == MoveType.Unique)
            {
                return DescisionState.Dodge;
            }
            else
            {
                switch (UnityEngine.Random.Range(0, 3))
                {
                    case 0:
                        return DescisionState.Parry;
                    case 1:
                        return DescisionState.Dodge;
                    case 2:
                        return DescisionState.Guard;
                    default:
                        return DescisionState.Parry;
                }
            }
        }
    }

    public float CalculateRiskOfDefending()
    {
        if (Opponent.currentState != ChampionState.Attacking)
        {
            return 100f;
        }
        else
        {
            bool canDodge = !Opponent.CurrentMove.HasProperty(MoveProperty.Undodgeable);
            bool canParry = Opponent.CurrentMove.moveType != MoveType.Unique;
            float val = 0;
            if (canDodge)
            {
                val -= 1f;
            }
            if (canParry)
            {
                val -= 1f;
            }
            if (canParry && canParry)
            {
                val -= 1f;
            }
            if (!canParry && !canDodge)
            {
                val += 1f;
            }
            return val;
        }
    }

    public List<Tuple<float, MoveType>> CalculateRiskOfAttackingWithBestMove()
    {
        int oppTimeToHit = Opponent.currentState == ChampionState.Attacking ? Opponent.MSTimeUntilActionCompletes() : 0;
        List<MoveData> options = GetMoves();
        List<Tuple<float, MoveType>> riskOfOptions = new List<Tuple<float, MoveType>>();

        if (options.Count > 0)
        {
            foreach (MoveData move in options)
            {

                int timeDiff = move.timeToComplete - oppTimeToHit;
                float moveRisk = (float)timeDiff / (float)move.timeToComplete;

                if (move.damage > 0)
                    moveRisk *= move.damage / 10f;

                if (lastUsedMove != null && move.moveType == lastUsedMove.moveType)
                {
                    moveRisk *= 2f;
                }
                if (Opponent.currentState == ChampionState.Attacking)
                {
                    if (move.HasProperty(MoveProperty.Hyperarmor))
                    {
                        bool willHitBeforeActive = oppTimeToHit < move.hyperArmorActiveFramesStart;
                        if (!willHitBeforeActive && champion.currentHealth > Opponent.CurrentMove.damage)
                        {
                            moveRisk *= 0.5f;
                        }
                        else if (willHitBeforeActive)
                        {
                            moveRisk *= 2f;
                        }
                    }
                    else if (Opponent.CurrentMove.HasProperty(MoveProperty.Hyperarmor))
                    {
                        bool canSurvive = champion.currentHealth > Opponent.CurrentMove.damage;
                        bool opponentCanSurvive = Opponent.currentHealth > move.damage;
                        if (!canSurvive && opponentCanSurvive)
                        {
                            moveRisk *= 1.5f;
                        }
                        else if (canSurvive && !opponentCanSurvive)
                        {
                            moveRisk *= 0.5f;
                        }

                    }
                }

                riskOfOptions.Add(new Tuple<float, MoveType>(moveRisk, move.moveType));
            }
        }


        return riskOfOptions;
    }

    public List<MoveData> GetMoves()
    {
        return champion.AvailableMoves.Select(m => Instantiate<MoveData>(m)).ToList();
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
