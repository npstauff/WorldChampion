using UnityEngine;

[CreateAssetMenu(fileName = "FullGuard", menuName = "Scriptable Objects/FullGuard")]
public class FullGuard : ScriptableObject
{
    public string guardName;

    public MoveData followUp;

    public float staminaEntryCost = 15f;
    public float staminaDrainSpeed = 1f;
    public AnimationClip clip;
}
