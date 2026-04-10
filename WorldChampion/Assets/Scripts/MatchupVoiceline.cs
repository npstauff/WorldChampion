using UnityEngine;



[CreateAssetMenu(fileName = "MatchupPair", menuName = "Scriptable Objects/MatchupVoiceline")]
public class Matchup : ScriptableObject
{
    [System.Serializable]
    public class MatchupVoiceline
    {
        public ChampionData data;
        public AudioClip line;

        [TextArea]
        public string textSpoken;
    }

    public MatchupVoiceline player1, player2;
}