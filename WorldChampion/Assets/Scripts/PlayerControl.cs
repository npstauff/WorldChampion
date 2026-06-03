using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [HideInInspector]
    public bool active = false;
    ChampionBase champion;

    ChampionBase Champion
    {
        get
        {
            if (champion == null)
            {
                champion = GetComponent<ChampionBase>();
            }
            return champion;
        }
    }

    private void Start()
    {
        champion = GetComponent<ChampionBase>();
    }
    public void OnMovement(InputValue value)
    {
        Vector2 moveInput = value.Get<Vector2>();
        //if (Champion.IsInverted)
        //{
        //    moveInput = -moveInput;
        //}
        if (active)
        {
            Champion.SetMovement(moveInput);
        }
        else
        {
            Champion.SetMovement(Vector2.zero);
        }
    }

    public void OnCancel(InputValue value)
    {
        champion.TryCancelMove();
    }

    public void OnFullGuard(InputValue value)
    {
        if (active)
        {
            if (value.isPressed)
            {
                Champion.EnterFullGuard();
            }
            else
            {

                Champion.ExitFullGuard();
            }
        }
    }

    public void OnPause(InputValue value)
    {
        UiManager.I.TogglePaused();
    }

    public void OnLight(InputValue value)
    {
        if (value.isPressed && active)
        {
            Champion.OnMovePerformed(MoveType.Light);
        }
    }

    public void OnHeavy(InputValue value)
    {
        if (value.isPressed && active)
        {
            Champion.OnMovePerformed(MoveType.Heavy);
        }
    }

    public void OnUnique(InputValue value)
    {
        if (value.isPressed && active)
        {
            Champion.OnMovePerformed(MoveType.Unique);
        }
    }

    public void OnDodge(InputValue value)
    {
        if (value.isPressed && active)
        {
            Champion.OnDodgePerformed();
        }
    }
}
