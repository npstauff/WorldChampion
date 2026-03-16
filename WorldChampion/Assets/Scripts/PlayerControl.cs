using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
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
        Champion.SetMovement(moveInput);
    }

    public void OnLight(InputValue value)
    {
        if (value.isPressed)
        {
            Champion.OnMovePerformed(MoveType.Light);
        }
    }

    public void OnHeavy(InputValue value)
    {
        if (value.isPressed)
        {
            Champion.OnMovePerformed(MoveType.Heavy);
        }
    }

    public void OnUnique(InputValue value)
    {
        if (value.isPressed)
        {
            Champion.OnMovePerformed(MoveType.Unique);
        }
    }

    public void OnDodge(InputValue value)
    {
        if (value.isPressed)
        {
            Champion.OnDodgePerformed();
        }
    }
}
