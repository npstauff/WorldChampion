using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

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
    Dodge,
    Trapped,
    GameOver,
    FullGuard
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

public class ChampionActionCallbacks
{
    public ChampionActionCallbacks()
    {
        OnAttackFinished = new UnityEvent();
        OnMovePerformed = new UnityEvent<MoveData>();
        OnResetToIdle = new UnityEvent();
    }

    public UnityEvent OnAttackFinished;
    public UnityEvent<MoveData> OnMovePerformed;
    public UnityEvent OnResetToIdle;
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
    public Moveset moveset
    {
        get
        {
            return championData.moveset;
        }
    }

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

    //[HideInInspector]
    public int roundsWon = 0;

    public int PlayerIndex
    {
        get
        {
            return PlayerManager.Instance.players.IndexOf(this);
        }
    }

    ChampionActionCallbacks actionCallbacks = new ChampionActionCallbacks();

    public ChampionActionCallbacks ActionCallbacks
    {
        get
        {
            return actionCallbacks;
        }
    }

    [Header("State")]
    [HideInInspector]
    public ChampionState currentState = ChampionState.Idle;
    public int bufferWindow = 200; // The time before the move ends during which you can buffer the next move, in milliseconds
    public LayerMask hitMask;

    [Header("References")]
    public Transform attackPoint;
    public float range;

    [Range(0f, 1f)]
    public float closestWalkingDistanceComparedToRange = 0.9f;
    public GameObject modelContainer;
    public GameObject modelPrefab;
    private Animator modelAnimator
    {
        get
        {
            return ModelReferencer.animator;
        }
    }
    public GameObject stanceBreakIcon;
    public Transform center;
    public ChampionAudioController audioController;
    public ChampionVoicelineController voicelineController;
    public GameObject OOSIcon;
    public string hitCollisionTag = "HitCollision";
    public CloneEffectBuilder undodgeableEffect;
    [HideInInspector]
    public ChampionModelReferencer _modelReferencer;
    AnimatorOverrideController _animatorOverrideController;
    string currentAttackClipName = "Normal";
    public ChampionModelReferencer ModelReferencer
    {
        get
        {
            if (_modelReferencer == null)
            {
                if (modelContainer.transform.childCount > 0)
                {
                    Destroy(modelContainer.transform.GetChild(0).gameObject);
                }
                GameObject modelPref = Instantiate(modelPrefab, modelContainer.transform);
                modelPref.transform.localPosition = Vector3.zero;
                _modelReferencer = modelPref.GetComponent<ChampionModelReferencer>();
            }
            return _modelReferencer;
        }
    }

    [Header("Particles")]
    public ParticleSystem deathRing;
    public ParticleSystem slashParticle;
    public ParticleSystem deathSlash;
    public ParticleSystem dodgeParticles;


    [Header("Debug")]
    public bool mortal;
    public bool invertOnStartup = false;

    float timeSinceLastAttack = 0;
    float timeSinceDodge = 0;

    bool hasBeenParried = false;
    ParryType parryWindow = ParryType.None;

    bool feinting = false;

    bool inKnockback;
    float knockBackDistance;
    public int knockBackTimeMs = 600;

    [HideInInspector]
    public int numParries;

    [HideInInspector]
    public int numDodges;

    [HideInInspector]
    public int damageTaken;
    PlayerEffectManager playerGlowManager
    {
        get
        {
            return ModelReferencer.effectManager;
        }
    }

    bool InIdleOrRecovery
    {
        get
        {
            return currentState == ChampionState.Idle || currentState == ChampionState.Recovery;
        }
    }

    bool isOutOfStamina = false;

    public bool OutOfStamina
    {
        get
        {
            return isOutOfStamina;
        }
    }

    public bool IsAttacking
    {
        get
        {
            return currentState == ChampionState.Attacking;
        }
    }

    public bool CanFeint
    {
        get
        {
            if (IsAttacking && CurrentMove != null && CurrentMove.moveType != MoveType.Light && !currentMoveCompleted && timeSinceLastAttack < FeintWindow)
            {
                if (CurrentMove.moveType == MoveType.Heavy || CurrentMove.canBeCanceled)
                {
                    return true;
                }
            }
            return false;
        }
    }

    List<MoveProperty> currentProps = new List<MoveProperty>();

    public bool currentlyInHyperArmor = false;

    public void SetMovement(Vector2 moveDirection)
    {
        this.moveDirection = moveDirection; //Vector2.Lerp(this.moveDirection, moveDirection, movementLerpSpeed * Time.deltaTime);
    }

    public void DoSlowTime(float scale, int lengthinMS)
    {
        float current = Time.timeScale;
        Time.timeScale = scale;
        actionTimer.RunFreeTimer(lengthinMS, () =>
        {
            Time.timeScale = current;
        });
    }

    public void Knockback(float distance)
    {
        knockBackDistance = distance;
        inKnockback = true;
        actionTimer.RunParallelTimer(knockBackTimeMs, () =>
        {
            inKnockback = false;
        });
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

    private bool currentMoveCompleted = false;

    public bool CurrentMoveCompleted
    {
        get
        {
            return CurrentMove != null && currentMoveCompleted;
        }
    }

    public List<MoveData> AvailableMoves
    {
        get
        {
            return _availableMoves;
        }
    }

    bool _canBuffer;

    public bool CanBufferMove
    {
        get
        {
            bool stateCorrect = currentState == ChampionState.Parry;
            return stateCorrect || _canBuffer;//stateCorrect && MSTimeUntilActionCompletes() <= bufferWindow && AvailableMoves.Count > 0;
        }
    }

    public float FeintWindow
    {
        get
        {
            return 0.3f;
        }
    }

    /// <summary>
    /// The point before the attack lands that the move is canceled
    /// </summary>
    public int FeintCancelPoint
    {
        get
        {
            return 300;
        }
    }

    MoveData bufferedMove;

    bool canChainInCurrentRecovery = false;
    public float movementLerpSpeed;

    public ParticleSystem GetParryEffect(EffectHand hand)
    {


        return hand == EffectHand.Left ? ModelReferencer.parryEffectLeft : ModelReferencer.parryEffectRight;

    }

    public GameObject GetHitEffect(EffectHand hand)
    {


        return hand == EffectHand.Left ? ModelReferencer.hitEffectLeft : ModelReferencer.hitEffectRight;

    }

    public bool IsInverted
    {
        get
        {
            return inverted;
        }
    }

    public void SetParried(ParryType type)
    {
        hasBeenParried = true;
        parryWindow = type;
    }

    public void Invert()
    {
        inverted = !inverted;
        modelContainer.transform.RotateAround(transform.position, Vector3.up, 180);
    }

    public void SetModelReferencer()
    {

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        SetMovesToOpeners();
        currentHealth = championData.health;
        currentStamina = championData.stamina;


        if (invertOnStartup)
        {
            Invert();
        }



        _animatorOverrideController = new AnimatorOverrideController(modelAnimator.runtimeAnimatorController);
        modelAnimator.runtimeAnimatorController = _animatorOverrideController;
        _animatorOverrideController["Hitstun"] = championData.hitstunAnimation;
        _animatorOverrideController["HitstunUnique"] = championData.hitstunAnimationUnique;
        _animatorOverrideController["Dodge"] = championData.dodgeAnimation;
        _animatorOverrideController["Parry"] = championData.parryAnimation;
        _animatorOverrideController["Idle"] = championData.idle;
        _animatorOverrideController["Walking"] = championData.walkCycle;

        if (championData.hasFullGuard)
            _animatorOverrideController["FullGuard"] = championData.fullGuard.clip;

        modelAnimator.SetFloat("WalkMultiplier", championData.walkSpeed);
    }

    public void SetMovesToOpeners()
    {
        _availableMoves.Clear();
        foreach (var move in moveset.openers)
        {
            _availableMoves.Add(Instantiate(move));
        }
        _currentMove = null;
    }

    public bool CanMove(Vector2 direction)
    {
        if (Opponent(out ChampionBase opp))
        {
            float distance = Vector3.Distance(transform.position, opp.transform.position);
            if (opp.transform.position.x > transform.position.x && direction.x > 0 && distance >= range * closestWalkingDistanceComparedToRange)
            {
                return true;
            }
            else if (opp.transform.position.x < transform.position.x && direction.x < 0 && distance >= range * closestWalkingDistanceComparedToRange)
            {
                return true;
            }
            else if ((direction.x > 0 && opp.transform.position.x < transform.position.x) || (direction.x < 0 && opp.transform.position.x > transform.position.x))
            {
                return true;
            }
        }
        else
        {
            return true;
        }
        return false;
    }

    public void ToggleCurrentKnockback(bool on)
    {
        actionTimer.ToggleLocalTimersByTag("knockback", on);
        inKnockback = on;
    }

    // Update is called once per frame
    protected void Update()
    {
        if (moveDirection != Vector2.zero && (currentState == ChampionState.Idle))
        {
            float speed = moveSpeed;
            if (isOutOfStamina)
            {
                speed *= 0.5f; // Move at half speed when out of stamina
            }
            moveDirection.y = 0;
            Vector2 finalDirection = moveDirection * speed;
            if (CanMove(moveDirection))
            {
                transform.Translate(finalDirection * Time.deltaTime);
            }
        }
        if (currentState != ChampionState.GameOver)
        {
            float blendSpeed = IsInverted ? -moveDirection.x : moveDirection.x;

            modelAnimator.SetFloat("WalkSpeed", blendSpeed);
        }
        else
        {
            modelAnimator.SetFloat("WalkSpeed", 0f);
        }

        if (currentState == ChampionState.Attacking && _currentMove.hasForwardMovement)
        {
            float movement = _currentMove.ForwardMovementPerFrame();
            Vector2 dir = new Vector2(IsInverted ? -1 : 1, 0) * movement;

            if (CanMove(dir))
            {
                transform.Translate(dir);
            }
        }

        if (inKnockback)
        {
            float amt = knockBackDistance * (Time.deltaTime / (knockBackTimeMs / 1000f));
            Vector2 dir = new Vector2(IsInverted ? 1 : -1, 0) * amt;

            if (CanMove(dir))
            {
                transform.Translate(dir);
            }
        }


        timeSinceLastAttack += Time.deltaTime;
        timeSinceDodge += Time.deltaTime;

        if (timeSinceLastAttack > staminaRegenDelay && timeSinceDodge > staminaRegenDelay)
        {
            currentStamina += staminaRegen * Time.deltaTime; // Regenerate stamina over time
            currentStamina = Mathf.Min(currentStamina, championData.stamina); // Cap stamina at max
            if (currentStamina >= championData.stamina && isOutOfStamina)
            {
                isOutOfStamina = false;
                modelAnimator.SetFloat("WalkMultiplier", championData.walkSpeed);
            }
        }

        OOSIcon.SetActive(isOutOfStamina);

        if (currentState == ChampionState.FullGuard)
        {
            SubtractStamina(championData.fullGuard.staminaDrainSpeed * Time.deltaTime);
        }



        ModelReferencer.debugTimingSlider.gameObject.SetActive(IsAttacking);
        ModelReferencer.parryDebugTimingSlider.gameObject.SetActive(IsAttacking);
        ModelReferencer.perfectParryDebugTimingSlider.gameObject.SetActive(IsAttacking);

        if (IsAttacking && !hasBeenParried)
        {
            float percentDone = (timeSinceLastAttack * 1000) / CurrentMove.timeToComplete;
            float parryPoint = (float)(CurrentMove.timeToComplete - championData.parryWindow) / CurrentMove.timeToComplete;
            float perfectParryPoint = (float)(CurrentMove.timeToComplete - championData.perfectParryWindow) / CurrentMove.timeToComplete;

            ModelReferencer.debugTimingSlider.value = percentDone;
            ModelReferencer.parryDebugTimingSlider.value = parryPoint;
            ModelReferencer.perfectParryDebugTimingSlider.value = perfectParryPoint;
        }

    }

    public void OnMovePerformed(MoveType type)
    {
        MoveData move = GetMove(type);
        bool isSoftFeint = false;
        if (move == null)
        {
            if (CurrentMove != null)
            {
                move = CurrentMove.softFeintOptions.Find(m => m.moveType == type);
                isSoftFeint = true;
            }
        }
        if (move != null)
        {
            PerformMove(move, isSoftFeint: isSoftFeint);
        }
    }

    public MoveData GetMove(MoveType type)
    {
        return AvailableMoves.Find(move => move.moveType == type);
    }

    public void PerformMove(MoveData move)
    {
        PerformMove(move, ParryType.None);
    }

    public void PerformMove(MoveData move, ParryType forcedParryType = ParryType.None, bool smoothTransition = false, bool isSoftFeint = false)
    {
        if (currentState == ChampionState.Idle || currentState == ChampionState.Recovery)
        {
            ParryType p = forcedParryType == ParryType.None ? CheckForParry(move) : forcedParryType;
            if (p != ParryType.None)
            {

                PrepareToParry(p);
                return;
            }
        }

        if (!isOutOfStamina && (currentState == ChampionState.Idle || currentState == ChampionState.Recovery))
        {
            if (currentState == ChampionState.Recovery && !canChainInCurrentRecovery)
            {
                return; // You can only perform a move during recovery if the move you performed has a chain condition that allows it
            }
            actionCallbacks.OnMovePerformed.Invoke(Instantiate(move));

            SetCurrentState(ChampionState.Attacking);
            SetCurrentMove(move);
            SubtractStamina(move.staminaCost);
            timeSinceLastAttack = 0;
            playerGlowManager.SetGlow(move.GlowEffect.headGlow, move.GlowEffect.armGlow, move.GlowEffect.legGlow, move.GlowEffect.glowColor);
            PlayCurrentMoveAnimation(0, smoothTransition);
            audioController.PlayMoveWindup(Instantiate(move));

            //modelAnimator.SetBool("Attack", true);

            currentProps.Clear();
            currentProps.AddRange(_currentMove.properties);

            CheckProperties();
            PlayMoveVoiceline();

            if (_currentMove.properties.Contains(MoveProperty.Undodgeable))
            {
                undodgeableEffect.ActivateEffect(move.timeToComplete);
            }

            actionTimer.RunTimer(move.timeToComplete, () =>
            {
                currentlyInHyperArmor = false;
                TryDealDamage();
            });
        }
        else
        {
            if (CanFeint && !isOutOfStamina && CurrentMove.softFeintOptions.Count > 0 && CurrentMove.softFeintOptions.Select(m => m.moveType).Contains(move.moveType))
            {
                MoveData feint = CurrentMove.softFeintOptions.Where(m => m.moveType == move.moveType).ToList()[0];
                TryCancelMove(true, feint.Ref);
            }
            else if (CanBufferMove && !isSoftFeint)
            {
                bufferedMove = Instantiate(move);
            }

        }
        if (feinting)
        {
            TryCancelMove();
        }
    }

    public void PlayMoveVoiceline()
    {
        float val = UnityEngine.Random.Range(0f, 1f);
        if (_currentMove.hasVoiceline && val <= _currentMove.voicelineChance && _currentMove.voicelines.Count > 0)
        {
            voicelineController.PlayClip(_currentMove.voicelines[UnityEngine.Random.Range(0, _currentMove.voicelines.Count)]);
        }
        else
        {
            audioController.PlayExertion(_currentMove.moveType);
        }
    }

    public void EnterFullGuard()
    {
        if (InIdleOrRecovery && !isOutOfStamina && championData.hasFullGuard)
        {
            SubtractStamina(championData.fullGuard.staminaEntryCost);
            SetCurrentState(ChampionState.FullGuard);
            modelAnimator.SetBool("FullGuard", true);
        }
    }

    public void ExitFullGuard()
    {
        if (currentState == ChampionState.FullGuard)
        {
            ResetToIdle(resetMoves: false);
        }
        modelAnimator.SetBool("FullGuard", false);
    }

    public void CheckProperties()
    {
        if (currentProps.Contains(MoveProperty.Hyperarmor))
        {
            actionTimer.RunParallelTimer(_currentMove.hyperArmorActiveFramesStart, () =>
            {
                ActivateHyperArmor();
            });
        }
    }

    public void ActivateHyperArmor()
    {
        if (currentState == ChampionState.Attacking)
        {
            currentlyInHyperArmor = true;
            playerGlowManager.FadeHyperArmor(true);
        }
    }

    public void DeactivateHyperArmor()
    {
        currentlyInHyperArmor = false;
        playerGlowManager.FadeHyperArmor(false);
    }

    public void PrepareToParry(ParryType p)
    {
        Opponent(out ChampionBase opponent, true);
        if (!opponent.hasBeenParried && !opponent.currentMoveCompleted)
        {
            SetAnimationTimeToMatchTarget(championData.parryAnimation, opponent.MSTimeUntilActionCompletes(), false);
            SetCurrentState(ChampionState.Parry);
            modelAnimator.SetBool("IsParrying", true);
            canChainInCurrentRecovery = true;
            opponent.SetParried(p);
        }
    }

    public void DoParry(ParryType type)
    {

        if (Opponent(out ChampionBase opponent, true))
        {
            numParries++;
            CrowdManager.Instance.CrowdExcitement(type == ParryType.Normal ? CrowdLevel.Medium : CrowdLevel.High, PlayerIndex);
            voicelineController.PlayParry(type);
            DoParryAnim(type, opponent);
            opponent.DoParriedAnim(type);
            audioController.PlayParry(type);
            GetParryEffect(EffectHand.Right).Play();
            int ringIndex = type == ParryType.Perfect ? 1 : 0;
            VFXManager.CreateShockwave(GetParryEffect(EffectHand.Right).transform.position, 0.25f, 3.2f, ringIndex);
            VFXManager.ParryReaction(type);
        }
    }

    public void DoParryAnim(ParryType type, ChampionBase opponent)
    {
        SetCurrentState(ChampionState.Parry);
        if (type == ParryType.Perfect)
        {
            _availableMoves.Clear();
            _availableMoves.Add(Instantiate(moveset.parryCounter));
        }
        actionTimer.RunTimer(VFXManager.PARRY_LENGTH, () =>
        {
            modelAnimator.SetBool("IsParrying", false);

            opponent.EnterHitstun(championData.counterWindow + moveset.parryCounter.timeToComplete, MoveType.Light);
            if (type == ParryType.Perfect)
            {
                EnterRecovery(moveset.parryCounter.timeToComplete, false);
            }
            else
            {
                EnterHitstun(championData.counterWindow + moveset.parryCounter.timeToComplete, MoveType.Light);
                if (opponent.modelAnimator.speed != 1f)
                {
                    opponent.modelAnimator.speed = 1f;
                }
            }

        });
    }

    public void DoParriedAnim(ParryType type)
    {
        playerGlowManager.ClearGlow();
        modelAnimator.speed = 0f;
        hasBeenParried = false;
        parryWindow = ParryType.None;
        //PlayCurrentMoveAnimation(GetHitTime(_currentMove));
        SetCurrentState(ChampionState.Parry);
        actionTimer.Cancel();
        actionTimer.RunParallelTimer(VFXManager.PARRY_LENGTH, () =>
        {
            CancelAttackAnimation(0.1f);
            modelAnimator.speed = 1f;
        });
    }

    public void PlayCurrentMoveAnimation(float spefTime = 0f, bool smoothTransition = false)
    {
        SetAnimationTimeToMatchTarget(_currentMove.animationClip, _currentMove.timeToComplete, true, _currentMove.hitFrameStart);

        _animatorOverrideController[currentAttackClipName] = _currentMove.animationClip;

        if (smoothTransition)
        {
            modelAnimator.CrossFade("attack", 0.1f, 1, spefTime);
        }
        else
        {
            modelAnimator.Play("attack", 1, spefTime);
        }
    }

    public float GetHitTime(MoveData move)
    {
        int totalFrames = Mathf.RoundToInt(move.animationClip.length * move.animationClip.frameRate);
        int hitFrame = move.hitFrameStart;
        float timePerFrame = move.animationClip.length / (float)totalFrames;
        float timeToHitFrame = hitFrame * timePerFrame;
        return timeToHitFrame;
    }

    public void SetAnimationTimeToMatchTarget(AnimationClip clip, int moveTime, bool useStartFrame, int clipHitFrmae = 0)
    {
        float targetTime = moveTime / 1000f;

        int totalFrames = Mathf.RoundToInt(clip.length * clip.frameRate);

        int hitFrame = useStartFrame ? clipHitFrmae : totalFrames;

        if (hitFrame > totalFrames || hitFrame <= 0)
        {
            hitFrame = totalFrames;
        }

        float timePerFrame = clip.length / (float)totalFrames;
        float timeToHitFrame = hitFrame * timePerFrame;

        float animationLength = timeToHitFrame;

        float speedMultiplier = (float)animationLength / targetTime;
        modelAnimator.SetFloat("AnimSpeed", speedMultiplier);
    }

    public void TryDealDamage()
    {
        if (hasBeenParried)
        {
            if (Opponent(out ChampionBase opp, true))
            {
                opp.DoParry(parryWindow);
            }
        }
        else
        {

            if (Opponent(out ChampionBase opponent))
            {
                SetCanChain(true);
                opponent.TakeHit(Instantiate(_currentMove), this);
            }
            else
            {
                SetCanChain(false);
            }
        }
        if (currentState == ChampionState.Idle || currentState == ChampionState.Attacking)
        {
            AnimatorStateInfo stateInfo = modelAnimator.GetCurrentAnimatorStateInfo(1);
            float normalizedTime = stateInfo.normalizedTime;
            float total = stateInfo.length;
            float timeLeft = Mathf.Max(0, 1f - normalizedTime) * total / modelAnimator.GetFloat("AnimSpeed");
            _canBuffer = canChainInCurrentRecovery;
            SetAvailableMoves();
            currentMoveCompleted = true;
            actionTimer.RunTimer(timeLeft, () =>
            {
                playerGlowManager.ClearGlow();
                actionCallbacks.OnAttackFinished.Invoke();
                EnterRecovery(RecoveryFromMove(_currentMove.moveType));
            });
        }
    }

    public void DebugReset()
    {
        ResetToIdle();
        playerGlowManager.ClearGlow();
    }

    public void StanceBreak()
    {
        CancelAttack();
        playerGlowManager.ClearGlow();
        SetCurrentState(ChampionState.Trapped);
        modelAnimator.SetBool("StanceBreak", true);
        VFXManager.CreateShockwave(center.transform.position, 0.4f, 3.2f);
        VFXManager.BigRing(center);
        audioController.PlayStanceBreak();
        SlashEffect();
        actionTimer.RunTimer(championData.stanceBreakTime, () =>
        {
            ResetToIdle();
        });

        actionTimer.RunParallelTimer(championData.stanceBreakTime, () =>
        {
            modelAnimator.SetBool("StanceBreak", false);
        });
    }

    public void SetCanChain(bool didHit)
    {
        if (_currentMove.chainCondition == ChainCondition.OnHit)
        {
            canChainInCurrentRecovery = didHit;
        }
        else
        {
            canChainInCurrentRecovery = true;
        }
    }

    public void OnDodgePerformed()
    {
        if (currentState == ChampionState.Idle)
        {
            PerformDodge();
        }
    }

    public void TakeHit(MoveData incomingMove, ChampionBase opponent)
    {

        if (currentState == ChampionState.Dodge && !incomingMove.properties.Contains(MoveProperty.Undodgeable))
        {
            int dodgeTimeInMs = Mathf.FloorToInt(timeSinceDodge * 1000);//nathan is supergay and i, theo goedde is better then him at coding
            Debug.Log($"Time since dodge: {dodgeTimeInMs} ms");
            if (Mathf.Abs(dodgeTimeInMs - championData.perfectDodgeWindow) <= 10 || dodgeTimeInMs <= championData.perfectDodgeWindow)
            {
                numDodges++;
                DoPerfectDodge(opponent);
                Debug.Log("Perfect Dodge!");
            }
            else if (Mathf.Abs(dodgeTimeInMs - championData.dodgeWindow) <= 10 || dodgeTimeInMs <= championData.dodgeWindow)
            {
                numDodges++;
                // Successful dodge, no hitstun or damage
                opponent.SetCanChain(false);
                //dodgeParticles.Play();
                Debug.Log("Successful Dodge!");
                CrowdManager.Instance.CrowdExcitement(CrowdLevel.Low, PlayerIndex);
            }
            else
            {
                if (incomingMove.isStanceBreak)
                {
                    StanceBreak();
                }
                else
                {
                    TakeDamage(incomingMove);
                }
                Debug.Log("Dodge Failed!");
            }
        }
        else if (currentState == ChampionState.FullGuard && incomingMove.moveType != MoveType.Unique)
        {
            FullGuardBlockSuccessfull(opponent);
        }
        else
        {
            ToggleFullGuardAnimationState(false);
            if (incomingMove.isStanceBreak)
            {
                StanceBreak();
            }
            else
            {
                TakeDamage(incomingMove);
            }
        }
    }

    public void ResetEndRound()
    {
        currentHealth = championData.health;
        currentStamina = championData.stamina;
        SetCurrentState(ChampionState.Idle);
        SetMovesToOpeners();
        modelAnimator.Play("IdleState");
    }

    public void FullGuardBlockSuccessfull(ChampionBase opponent)
    {
        VFXManager.CreateShockwave(GetParryEffect(EffectHand.Right).transform.position, 0.25f, 3.2f, 7);
        VFXManager.ParryReaction(ParryType.Normal);
        opponent.EnterHitstun(MoveType.Unique);
        opponent.Knockback(0.2f);
        SlashEffect(GetParryEffect(EffectHand.Right).transform.position, false);
        audioController.PlayParry(ParryType.Normal);
        SetAvailableMoves(championData.fullGuard.followUp);
        canChainInCurrentRecovery = true;
        //ToggleFullGuardAnimationState(false);
        actionTimer.RunTimer(championData.fullGuard.followUp.timeToComplete + 400, () =>
        {
            SetAvailableMoves();
        });
    }

    public void ToggleFullGuardAnimationState(bool toggle)
    {
        modelAnimator.SetBool("FullGuard", toggle);
    }

    public void SlashEffect()
    {
        SlashEffect(Vector3.zero, true);
    }

    public void SlashEffect(Vector3 position, bool local)
    {
        if (!local)
        {
            slashParticle.transform.position = position;
        }
        else
        {
            slashParticle.transform.localPosition = position;
        }
        slashParticle.Play();
    }

    public void TakeDamage(MoveData incomingMove)
    {
        modelAnimator.SetBool("StanceBreak", false);
        damageTaken += (int)incomingMove.damage;
        currentHealth -= incomingMove.damage;
        ModelReferencer.effectManager.Flash();
        if (UnityEngine.Random.value > 0.7f)
        {
            CrowdManager.Instance.CrowdExcitement(CrowdLevel.Low, PlayerIndex == 0 ? 1 : 0);
        }
        if (currentHealth <= 0 && mortal)
        {
            Die();
            return;
        }
        else
        {
            if (UnityEngine.Random.Range(0f, 1f) < 0.1f)
            {
                voicelineController.PlayHurt();
            }
        }

        if (!currentlyInHyperArmor)
        {
            CancelAttack();
            playerGlowManager.ClearGlow();
            EnterHitstun(incomingMove.moveType);
        }
        else
        {
            playerGlowManager.PulseHyperArmor();
        }

        if (Opponent(out ChampionBase opp, true))
        {
            VFXManager.PlayHitEffect(opp.GetHitEffect(incomingMove.hand).transform, Instantiate(incomingMove), this);
            opp.audioController.PlayMoveHit(Instantiate(incomingMove));
        }
    }

    public void Die()
    {
        audioController.PlayDeath();
        CameraManager.I.ToggleDeathCam(true);
        SetCurrentState(ChampionState.GameOver);
        Time.timeScale = 0.01f;
        modelAnimator.Play("Empty", 1);
        modelAnimator.Play("Death");
        VFXManager.PlayPerfectParryShake();
        deathRing.Play();
        deathSlash.Play();
        if (Opponent(out ChampionBase opponent, true))
        {
            opponent.OpponentDied();
        }
        playerGlowManager.Die();

        actionTimer.RunFreeTimer(3f, () =>
        {
            Time.timeScale = 1f;
            CameraManager.I.ToggleDeathCam(false);
            PlayerManager.Instance.EndMatch(opponent);
            playerGlowManager.ReturnToNormalMat();
        });
    }

    public void OpponentDied()
    {
        SetCurrentState(ChampionState.GameOver);
        //SetAnimatorSpeed(0f);
    }

    public void SetAnimatorSpeed(float speed)
    {
        modelAnimator.SetFloat("AnimSpeed", speed);
    }

    public int MSTimeUntilActionCompletes()
    {
        return actionTimer.TimeInMillisecondsRemaining;
    }

    public bool CurrentAttackIsParryable
    {
        get
        {
            return currentState == ChampionState.Attacking
                && _currentMove != null
                && _currentMove.moveType != MoveType.Unique;
        }
    }

    //private void OnCollisionExit(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag(hitCollisionTag) && collision.gameObject.transform.root != transform)
    //    {
    //        CheckForHit();
    //    }
    //}

    public void CheckForHit()
    {
        if (Opponent(out ChampionBase opponent) && opponent.currentState == ChampionState.Attacking)
        {
            opponent.TryDealDamage();
        }
    }

    public ParryType CheckForParry(MoveData incoming)
    {

        if (Opponent(out ChampionBase opponent) && opponent.currentState == ChampionState.Attacking)
        {
            if (opponent.CurrentMove.moveType == MoveType.Unique
                || incoming.moveType == MoveType.Unique
                || incoming.moveType != opponent.CurrentMove.moveType || opponent.feinting)
            {
                return ParryType.None; // You must parry with the same type of move, and unique moves cannot be parried
            }
            int timeUntilHitLeft = opponent.MSTimeUntilActionCompletes();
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
        CrowdManager.Instance.CrowdExcitement(CrowdLevel.High, PlayerIndex);
        _availableMoves.Clear();
        _availableMoves.Add(Instantiate(moveset.dodgeCounter));
        voicelineController.PlayDodge();
        int timeToCounter = moveset.dodgeCounter.timeToComplete + championData.counterWindow;
        opponent.RespondToDodgeCounter(timeToCounter);
        VFXManager.CreateShockwave(center.position, ringMask: 4);
        DoSlowTime(0.5f, 120);
        undodgeableEffect.SpawnClone(new Color(1, 1, 1, 0.6f), Color.clear, false);
        canChainInCurrentRecovery = true;
        EnterRecovery(championData.counterWindow, false);
    }

    public void RespondToDodgeCounter(int counterTime)
    {
        CancelAttack();
        EnterHitstun(counterTime, MoveType.Light);
    }

    public void CancelAttack(float fadeDuration = 0f)
    {
        actionTimer.Cancel();
        CancelAttackAnimation(fadeDuration);
    }

    public void CancelAttackAnimation(float fadeDuration = 0f)
    {
        modelAnimator.CrossFade("Empty", fadeDuration);
        if (_currentMove != null && _currentMove.HasProperty(MoveProperty.Undodgeable))
        {
            undodgeableEffect.Deactivate();
        }
    }

    public void EnterHitstun(MoveType move)
    {

        EnterHitstun(HitstunAmount(move), move);
    }

    public void EnterHitstun(int hitstunLength, MoveType incomingMoveType)
    {
        playerGlowManager.ClearGlow();
        SetCurrentState(ChampionState.Hitstun);

        SetAnimationTimeToMatchTarget(championData.hitstunAnimation, hitstunLength, false);
        modelAnimator.Play(incomingMoveType == MoveType.Unique ? "Hitstun Unique" : "Hitstun", 0, 0);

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


    public bool Opponent(out ChampionBase opponent, bool infiniteRange = false)
    {
        opponent = null;
        Collider[] others = Physics.OverlapSphere(center.position, infiniteRange ? float.MaxValue : range, hitMask);
        if (others.Length > 0)
        {
            foreach (Collider collider in others)
            {
                if (collider.GetComponent<ChampionBase>() != null && collider.gameObject != gameObject)
                {
                    opponent = collider.GetComponent<ChampionBase>();
                    return true;
                }
            }
        }
        return false;
    }

    public void SetCurrentMove(MoveData move)
    {
        _currentMove = Instantiate(move);
    }

    public void PerformDodge(float forcedTime = float.NegativeInfinity)
    {
        SetCurrentState(ChampionState.Dodge);
        SubtractStamina(10f);
        timeSinceDodge = 0;
        if (forcedTime != float.NegativeInfinity)
        {
            timeSinceDodge = Time.time - forcedTime;
        }
        SetAnimationTimeToMatchTarget(championData.dodgeAnimation, championData.dodgeLength, false);
        modelAnimator.SetTrigger("Dodge");
        actionTimer.RunTimer(championData.dodgeLength, () =>
        {
            canChainInCurrentRecovery = false;
            EnterRecovery(RecoveryType.Light);
        });
    }

    public void SubtractStamina(float amt)
    {
        currentStamina -= amt;
        if (currentStamina < 0)
        {
            currentStamina = 0;
            isOutOfStamina = true;
            modelAnimator.SetFloat("WalkMultiplier", championData.walkSpeed / 2);
            ExitFullGuard();
        }
    }

    public void UpdateWalkSpeed(float speed)
    {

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
        //I had originally had logic where you couldnt change state while out of stamina
        //i decided that in the end its better to just prevent attacking while OOS

        //if (isOutOfStamina)
        //{
        //    if (currentStamina >= championData.stamina || newState == ChampionState.Trapped)
        //    {
        //        currentState = newState;
        //    }
        //}
        //else
        //{
        //    currentState = newState;
        //}
        currentState = newState;
        stanceBreakIcon.SetActive(newState == ChampionState.Trapped);
        if (currentlyInHyperArmor)
        {
            Debug.Log("Deactivation of hyperarmor");
        }
        currentlyInHyperArmor = false;
    }

    public void EnterRecovery(RecoveryType type)
    {
        EnterRecovery((int)type);
    }

    public void EnterRecovery(int recoveryType, bool resetAvailableMoves = true)
    {
        _canBuffer = false;
        currentMoveCompleted = false;
        SetCurrentState(ChampionState.Recovery);
        if (resetAvailableMoves)
        {
            SetAvailableMoves();
        }
        if (bufferedMove != null && !isOutOfStamina)
        {
            //canChainInCurrentRecovery = true;
            Debug.Log($"Performing buffer: {bufferedMove.moveName}, {bufferedMove.timeToComplete}ms");
            PerformMove(bufferedMove);
            bufferedMove = null;
        }
        else
        {
            actionTimer.RunTimer(recoveryType, () =>
            {
                ResetToIdle();
            });
        }
    }

    public void SetAvailableMoves(params MoveData[] moves)
    {
        _availableMoves = new List<MoveData>();
        foreach (MoveData move in moves)
        {
            _availableMoves.Add(Instantiate(move));
        }
    }

    public void SetAvailableMoves()
    {
        if (_currentMove == null)
        {
            SetMovesToOpeners();
            return;
        }
        _availableMoves = new List<MoveData>();

        foreach (MoveData move in _currentMove.followUpOptions)
        {
            _availableMoves.Add(Instantiate(move));
        }
    }

    public void ResetToIdle(bool resetMoves = true)
    {
        actionCallbacks.OnResetToIdle?.Invoke();
        SetCurrentState(ChampionState.Idle);
        currentMoveCompleted = false;
        if (resetMoves)
            SetMovesToOpeners();
    }

    private void OnDrawGizmos()
    {
        if (attackPoint == null)
            return;
        if (Opponent(out ChampionBase opponent))
        {
            Gizmos.color = Color.red;
        }
        else
        {
            Gizmos.color = Color.green;
        }
        Gizmos.DrawWireSphere(attackPoint.position, range);
    }

    public void TryCancelMove(bool doSoftFeint, MoveData softFeint)
    {
        if (IsAttacking && (timeSinceLastAttack < FeintWindow || bufferedMove != null))
        {
            feinting = true;
        }
        //Move cancel
        if (CanFeint)
        {
            if (MSTimeUntilActionCompletes() < FeintCancelPoint)
            {
                PerformFeint();
            }
            else
            {
                actionTimer.RunParallelTimer(MSTimeUntilActionCompletes() - FeintCancelPoint, () =>
                {
                    if (doSoftFeint)
                    {
                        PerformSoftFeint(softFeint.Ref);
                    }
                    else
                    {
                        PerformFeint();
                    }
                });
            }
        }
    }

    public void TryCancelMove()
    {
        TryCancelMove(false, null);
    }

    public void PerformSoftFeint(MoveData move)
    {
        PerformFeint(false);
        actionTimer.Cancel();
        SetAvailableMoves(move);
        PerformMove(move.Ref, ParryType.None, true);
    }

    public void PerformFeint(bool cancelAttack = true)
    {
        if (feinting)
        {
            feinting = false;
            VFXManager.PlayFeintEffect(GetParryEffect(CurrentMove.hand).transform);

            if (cancelAttack)
                CancelAttack(0.1f);

            ResetToIdle();
            DeactivateHyperArmor();
            playerGlowManager.ClearGlow();
        }
    }
}
