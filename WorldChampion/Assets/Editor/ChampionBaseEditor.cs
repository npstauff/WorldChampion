using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ChampionBase), editorForChildClasses: true)]
public class ChampionBaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ChampionBase champion = (ChampionBase)target;

        EditorGUILayout.Space();
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Current State", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(champion.currentState.ToString());
        EditorGUILayout.LabelField("Can Buffer: " + champion.CanBufferMove);

        EditorGUILayout.LabelField("Time Remaining on Action Timer", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(champion.actionTimer.TimeInMillisecondsRemaining.ToString());
        EditorGUILayout.Slider(champion.actionTimer.TimeInMillisecondsRemaining, 0, champion.actionTimer.TotalTimeInMilliseconds);

        EditorGUILayout.LabelField("Current Move", EditorStyles.boldLabel);
        EditorGUILayout.LabelField(champion.CurrentMove != null ? champion.CurrentMove.ToString() : "None");

        EditorGUILayout.LabelField("Available Moves", EditorStyles.boldLabel);
        foreach (MoveData move in champion.AvailableMoves)
        {
            if (GUILayout.Button(move.moveName))
            {
                champion.OnMovePerformed(move.moveType);
            }
        }
        if (champion.AvailableMoves.Count == 0)
        {
            EditorGUILayout.LabelField("None");
        }
        EditorGUILayout.EndVertical();

        if (GUILayout.Button("Select Left Particle Effects"))
        {
            Selection.activeGameObject = champion.GetParryEffect(EffectHand.Left).gameObject;
        }
        if (GUILayout.Button("Select Right Particle Effects"))
        {
            Selection.activeGameObject = champion.GetParryEffect(EffectHand.Right).gameObject;
        }
        if (GUILayout.Button("Invert"))
        {
            champion.Invert();
        }
        if (GUILayout.Button("Debug Reset"))
        {
            champion.DebugReset();
        }
    }
}
