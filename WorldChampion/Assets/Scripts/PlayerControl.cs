using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    ChampionBase champion;

    private void Start()
    {
        champion = GetComponent<ChampionBase>();
    }
    public void OnMovement(InputValue value)
    {
        Vector2 moveInput = value.Get<Vector2>();
        champion.SetMovement(moveInput);
    }

    public void OnLight(InputValue value)
    {
        if (value.isPressed)
        {
            champion.OnMovePerformed(MoveType.Light);
        }
    }

    public void OnHeavy(InputValue value)
    {
        if (value.isPressed)
        {
            champion.OnMovePerformed(MoveType.Heavy);
        }
    }

    public void OnUnique(InputValue value)
    {
        if (value.isPressed)
        {
            champion.OnMovePerformed(MoveType.Unique);
        }
    }

    public void OnDodge(InputValue value)
    {
        if (value.isPressed)
        {
            champion.OnDodgePerformed();
        }
    }
}
