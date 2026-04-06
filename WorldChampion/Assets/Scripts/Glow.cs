using UnityEngine;

[CreateAssetMenu(fileName = "Glow", menuName = "Scriptable Objects/Glow")]
public class Glow : ScriptableObject
{
    [Range(0f, 1f)]
    public float headGlow;
    [Range(0f, 1f)]
    public float armGlow;
    [Range(0f, 1f)]
    public float legGlow;

    [ColorUsage(true, true)]
    public Color glowColor;
}
