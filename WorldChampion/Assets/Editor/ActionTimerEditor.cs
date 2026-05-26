using UnityEditor;

[CustomEditor(typeof(ActionTimer))]
public class ActionTimerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        ActionTimer timer = (ActionTimer)target;

        EditorGUILayout.LabelField("Time Scale: " + ActionTimer.ActionTimerTimeScale);

        if (timer.MainTimer != null)
        {
            TimerView(timer.MainTimer);
        }

        EditorGUILayout.Space();
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        foreach (SubTimer t in timer.ParallelTimers)
        {
            TimerView(t);
        }
        EditorGUILayout.EndVertical();

        ActionTimer.ActionTimerTimeScale = EditorGUILayout.Slider("Action Timer Time Scale", ActionTimer.ActionTimerTimeScale, 0f, 5f);
    }

    public void TimerView(SubTimer timer)
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField(timer.countdownTime.ToString());
        EditorGUILayout.LabelField("Free: " + timer.freeFromActionTimerScale);
        EditorGUILayout.EndVertical();
    }
}
