using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ChampionClass
{
    Light,
    Heavy,
    Hybrid,
    CounterAttacker,
    Precise,
    DodgeSpecialist
}

public enum ChampionState
{
    Idle,
    Attacking,
    Recovery,
    Hitstun,
    Parry,
    Parried,
    Dodge,
    Trapped,
    Trapping,
    OutOfStamina
}

public enum RecoveryType
{
    Light = 300,
    Heavy = 500,
    Unique = 400
}

public enum ParryType
{
    None,
    Normal,
    Perfect
}

public abstract class ChampionBase : MonoBehaviour
{
    

    public VFXManager VFXManager
    {
        get
        {
            return FindAnyObjectByType<VFXManager>();
        }
    }

    [Header("Champion Info")]
    public ChampionData championData;
    public Moveset moveset;

    [HideInInspector]
    public float currentHealth;
    [HideInInspector]
    public float currentStamina;

    public ActionTimer actionTimer;

    bool inverted = false;

    Vector2 moveDirection = Vector2.zero;
    float moveSpeed = 1.5f;
    public float staminaRegen = 5f;
    public float staminaRegenDelay = 1f;

    [Header("State")]
    [HideInInspector]
    public ChampionState currentState = ChampionState.Idle;

    [Header("References")]
    public Transform attackPoint;
    public float range;
    public Animator modelAnimator;
    

    [Header("Debug")]
    public Canvas debugCanvas;
    public TMP_Text stateText;
    public Slider healthSlider;
    public Slider staminaSlider;

    float timeSinceLastAttack = 0;
    float timeSinceDodge = 0;

    public void SetMovement(Vector2 moveDirection)
    {
        this.moveDirection = moveDirection;
    }

    List<MoveData> _availableMoves = new List<MoveData>();
    MoveData _currentMove;

    public MoveData CurrentMove
    {
        get
        {
            return _currentMove;
        }
    }

    public List<MoveData> AvailableMoves
    {
        get
        {
            return _availableMoves;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        SetMovesToOpeners();
        currentHealth = championData.health;
        currentStamina = championData.stamina;
        staminaSlider.maxValue = championData.stamina;
        healthSlider.maxValue = championData.health;
    }

    public void SetMovesToOpeners()
    {
        _availableMoves.Clear();
        foreach(var move in moveset.openers)
        {
            _availableMoves.Add(Instantiate(move));
        }
        _currentMove = null;
    }

    // Update is called once per frame
    protected void Update()
    {
        if(moveDirection != Vector2.zero && (currentState == ChampionState.Idle || currentState == ChampionState.OutOfStamina))
        {
            float speed = moveSpeed;
            if (currentState == ChampionState.OutOfStamina)
            {
                speed *= 0.5f; // Move at half speed when out of stamina
            }
            moveDirection.y = 0;
            transform.Translate(moveDirection * speed * Time.deltaTime);
            modelAnimator.SetFloat("WalkSpeed", moveDirection.x);
        }
        
        
        healthSlider.value = currentHealth;
        staminaSlider.value = currentStamina;

        timeSinceLastAttack += Time.deltaTime;
        timeSinceDodge += Time.deltaTime;

        if(timeSinceLastAttack > staminaRegenDelay)
        {
            currentStamina += staminaRegen * Time.deltaTime; // Regenerate stamina over time
            currentStamina = Mathf.Min(currentStamina, championData.stamina); // Cap stamina at max
            if(currentStamina >= championData.stamina && currentState == ChampionState.OutOfStamina)
            {
                SetCurrentState(ChampionState.Idle);
            }
        }

        stateText.text = currentState.ToString();
    }

    public void OnMovePerformed(MoveType type)
    {
        MoveData move = GetMove(type);
        if (move != null)
        {
            PerformMove(move);
        }
    }

    public MoveData GetMove(MoveType type)
    {
        return AvailableMoves.Find(move => move.moveType == type);
    }

    public void PerformMove(MoveData move)
    {
        if(currentState == ChampionState.Idle || currentState == ChampionState.Recovery)
        {
            ParryType p = CheckForParry(move);
            if(p == ParryType.None)
            {
                SetCurrentState(ChampionState.Attacking);
                SetCurrentMove(move);
                currentStamina -= move.staminaCost;
                if (currentStamina < 0)
                {
                    SetCurrentState(ChampionState.OutOfStamina);
                }
                timeSinceLastAttack = 0;
                PlayCurrentMoveAnimation();
                //modelAnimator.SetBool("Attack", true);
                actionTimer.RunTimer(move.timeToComplete, () =>
                {
                    TryDealDamage();

                });
            }
            else
            {
                DoParry(p);
            }
        }
    }

    public void DoParry(ParryType type)
    {
        if(Opponent(out ChampionBase opponent))
        {
            DoParryAnim(type, opponent);
            opponent.DoParriedAnim(type);
            VFXManager.ParryReaction(type);
        }
    }

    public void DoParryAnim(ParryType type, ChampionBase opponent)
    {
        modelAnimator.SetTrigger("StartParry");
        SetCurrentState(ChampionState.Parry);
        actionTimer.RunTimer(VFXManager.PARRY_LENGTH, () =>
        {
            modelAnimator.SetTrigger("EndParry");
            if(type == ParryType.Perfect)
            {
                SetCurrentState(ChampionState.Recovery);
                _availableMoves.Clear();
                _availableMoves.Add(Instantiate(moveset.parryCounter));
                actionTimer.RunTimer(moveset.parryCounter.timeToComplete, () =>
                {
                    ResetToIdle();
                });
                opponent.EnterHitstun(championData.counterWindow + moveset.parryCounter.timeToComplete);
            }
            else
            {
                ResetToIdle();
                opponent.ResetToIdle();
                opponent.modelAnimator.speed = 1f;
            }
        });
    }

    public void DoParriedAnim(ParryType type)
    {
        modelAnimator.speed = 0f;
        PlayCurrentMoveAnimation(0.95f);
        SetCurrentState(ChampionState.Parry);
        actionTimer.RunTimer(VFXManager.PARRY_LENGTH, () =>
        {
            modelAnimator.speed = 1f;
        });
    }

    public void PlayCurrentMoveAnimation(float spefTime = 0f)
    {
        SetAnimationTimeToMatchTarget(_currentMove.animationClip, _currentMove.timeToComplete);
        modelAnimator.Play("GenericAttack", 1, spefTime);
    }

    public void SetAnimationTimeToMatchTarget(AnimationClip clip, int moveTime)
    {
        float targetTime = moveTime / 1000f;

        int totalFrames = Mathf.RoundToInt(clip.length * clip.frameRate);

        float timePerFrame = clip.length / (float)totalFrames;
        float timeToHitFrame = totalFrames * timePerFrame;

        float animationLength = timeToHitFrame;

        float speedMultiplier = (float)animationLength / targetTime;
        modelAnimator.SetFloat("AnimSpeed", speedMultiplier);
    }

    public void TryDealDamage()
    {
        if (Opponent(out ChampionBase opponent))
        {
            opponent.TakeHit(Instantiate(_currentMove), this);
        }
        if(currentState == ChampionState.Idle || currentState == ChampionState.Attacking)
        {
            EnterRecovery(RecoveryFromMove(_currentMove.moveType));
        }
    }

    public void OnDodgePerformed()
    {
        if(currentState == ChampionState.Idle)
        {
            PerformDodge();
        }
    }

    public void TakeHit(MoveData incomingMove, ChampionBase opponent)
    {
        if(currentState == ChampionState.Idle
            || currentState == ChampionState.Attacking
            || currentState == ChampionState.Recovery
            || currentState == ChampionState.Hitstun
            || currentState == ChampionState.OutOfStamina)
        {
            TakeDamage(incomingMove);
        }
        else if (currentState == ChampionState.Dodge)
        {
            
            int dodgeTimeInMs = Mathf.RoundToInt(timeSinceDodge * 1000);//nathan is supergay and i, theo goedde is better then him at coding
            Debug.Log($"Time since dodge: {dodgeTimeInMs} ms");
            if (dodgeTimeInMs <= championData.perfectDodgeWindow)
            {
                DoPerfectDodge(opponent);
                Debug.Log("Perfect Dodge!");
            }
            else if (dodgeTimeInMs <= championData.dodgeWindow)
            {
                // Successful dodge, no hitstun or damage
                Debug.Log("Successful Dodge!");
            }
            else
            {
                TakeDamage(incomingMove);
                Debug.Log("Dodge Failed!");
            }
        }
    }

    public void TakeDamage(MoveData incomingMove)
    {
        CancelAttack();
        currentHealth -= incomingMove.damage;
        EnterHitstun(incomingMove.moveType);
    }

    public ParryType CheckForParry(MoveData incoming)
    {
        
        if (Opponent(out ChampionBase opponent) && opponent.currentState == ChampionState.Attacking)
        {
            if (opponent.CurrentMove.moveType == MoveType.Unique
                || incoming.moveType == MoveType.Unique
                || incoming.moveType != opponent.CurrentMove.moveType)
            {
                return ParryType.None; // You must parry with the same type of move, and unique moves cannot be parried
            }
            int timeUntilHitLeft = opponent.actionTimer.TimeInMillisecondsRemaining;
            Debug.Log($"Time until hit: {timeUntilHitLeft} ms");
            if (timeUntilHitLeft <= championData.perfectParryWindow && timeUntilHitLeft >= 0)
            {
                return ParryType.Perfect;
            }
            else if (timeUntilHitLeft <= championData.parryWindow)
            {
                return ParryType.Normal;
            }
            else
            {
                return ParryType.None;
            }
        }
        else { return ParryType.None; }
    }

    public void DoPerfectDodge(ChampionBase opponent)
    {
        _availableMoves.Clear();
        _availableMoves.Add(Instantiate(moveset.dodgeCounter));

        int timeToCounter = moveset.dodgeCounter.timeToComplete + championData.counterWindow;
        opponent.RespondToDodgeCounter(timeToCounter);
        
        SetCurrentState(ChampionState.Recovery);
        actionTimer.RunTimer(championData.counterWindow, () =>
        {
            ResetToIdle();
        });
    }

    public void RespondToDodgeCounter(int counterTime)
    {
        Debug.Log($"Dodged! Stunned for {counterTime}ms");
        CancelAttack();
        EnterHitstun(counterTime);
    }

    public void CancelAttack()
    {
        actionTimer.Cancel();
        modelAnimator.Play("Empty", 1, 0);
    }

    public void EnterHitstun(MoveType move)
    {
        EnterHitstun(HitstunAmount(move));
    }

    public void EnterHitstun(int hitstunLength)
    {
        SetCurrentState(ChampionState.Hitstun);

        SetAnimationTimeToMatchTarget(championData.hitstunAnimation, hitstunLength);
        modelAnimator.Play("Hitstun", 0, 0);

        actionTimer.RunTimer(hitstunLength, () =>
        {
            ResetToIdle();
        });
    }

    public int HitstunAmount(MoveType move)
    {
        switch (move)
        {
            case MoveType.Light:
                return 200;
            case MoveType.Heavy:
                return 200;
            case MoveType.Unique:
                return 800;
            default:
                return 0;
        }
    }


    public bool Opponent(out ChampionBase opponent)
    {
        opponent = null;
        Ray ray = new Ray(attackPoint.position, attackPoint.right);
        if(Physics.Raycast(ray, out RaycastHit hit, range))
        {
            opponent = hit.collider.GetComponent<ChampionBase>();
            return opponent != null;
        }
        return false;
    }

    public void SetCurrentMove(MoveData move)
    {
        _currentMove = Instantiate(move);
    }

    public void PerformDodge()
    {
        SetCurrentState(ChampionState.Dodge);
        timeSinceDodge = 0;
        SetAnimationTimeToMatchTarget(championData.dodgeAnimation, championData.dodgeLength);
        modelAnimator.SetTrigger("Dodge");
        actionTimer.RunTimer(championData.dodgeLength, () =>
        {
            ResetToIdle();
        });
    }

    public RecoveryType RecoveryFromMove(MoveType move)
    {
        switch (move)
        {
            case MoveType.Light:
                return RecoveryType.Light;
            case MoveType.Heavy:
                return RecoveryType.Heavy;
            case MoveType.Unique:
                return RecoveryType.Unique;
            default:
                return RecoveryType.Light;
        }
    }

    public void SetCurrentState(ChampionState newState)
    {
        if(currentState == ChampionState.OutOfStamina)
        {
            if(currentStamina >= championData.stamina)
            {
                currentState = newState;
            }
        }
        else
        {
            currentState = newState;
        }
    }

    public void EnterRecovery(RecoveryType recoveryType)
    {
        SetCurrentState(ChampionState.Recovery);
        SetAvailableMoves();
        actionTimer.RunTimer((int)recoveryType, () =>
        {
            ResetToIdle();
        });
    }

    public void SetAvailableMoves()
    {
        _availableMoves = new List<MoveData>();

        foreach (MoveData move in _currentMove.followUpOptions)
        {
            _availableMoves.Add(Instantiate(move));
        }
    }
    
    public void ResetToIdle()
    {
        SetCurrentState(ChampionState.Idle);
        SetMovesToOpeners();
    }

    private void OnDrawGizmos()
    {
        if (attackPoint == null)
            return;
        if(Opponent(out ChampionBase opponent))
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.green;
        }
        Gizmos.DrawLine(attackPoint.position, attackPoint.position + attackPoint.right * range);
    }
}
