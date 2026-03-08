using UnityEngine;
using System.Collections.Generic;
using System;

[Obsolete("This class is deprecated. Use MoveData class instead.")]
public class FollowupData : ScriptableObject
{
    public MoveData move;
    public ChainCondition condition;

    public List<FollowupData> followUpOptions = new List<FollowupData>();
}

