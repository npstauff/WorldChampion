public class GermanyChampion : ChampionBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        base.ActionCallbacks.OnMovePerformed.AddListener(StartMove);
        ActionCallbacks.OnAttackFinished.AddListener(AttackFinished);
    }

    public void StartMove(MoveData move)
    {
        if (move.moveType == MoveType.Heavy)
            ModelReferencer.effectManager.ToggleTrail("HammerTrail", true);
    }

    public void AttackFinished()
    {
        ModelReferencer.effectManager.ToggleTrail("HammerTrail", false);
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }
}
