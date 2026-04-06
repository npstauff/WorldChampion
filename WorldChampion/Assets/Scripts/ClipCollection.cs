using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ClipCollection", menuName = "Scriptable Objects/ClipCollection")]
public class ClipCollection : ScriptableObject
{
    public List<AudioClip> collection;

    public AudioClip GetRandomClip()
    {
        if (collection.Count == 0)
        {
            Debug.LogWarning("ClipCollection is empty!");
            return null;
        }
        return collection[Random.Range(0, collection.Count)];
    }

    public AudioClip GetClip(int index)
    {
        return collection[index];
    }
}
