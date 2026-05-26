using NaughtyAttributes;
using UnityEditor;
using UnityEngine;

public enum Allegience
{
    PlayerOne,
    PlayerTwo,
}

public class Bleacher : MonoBehaviour
{
    public int rows;
    public int cols;

    public float xDist, yDist, zDist;

    public float chanceToSpawn = 0.9f;

    public Transform startingPoint;
    public GameObject patronPrefab;



    private void Start()
    {
        CreatePatrons();
    }

    public void SetDecay(float decay)
    {
        foreach (Transform t in startingPoint.transform)
        {
            Patron p = t.GetComponent<Patron>();
            p.decaySpeed = decay;
        }
    }

    public void SetExcitementLevel(float level, int playerIndex = -1)
    {
        foreach (Transform t in startingPoint.transform)
        {
            Patron p = t.GetComponent<Patron>();
            p.SetExcitementLevel(level, playerIndex);
        }
    }

    public void SetExcitementLevel(float percentage, float level, int playerIndex)
    {
        float highestlevel = 0;

        foreach (Transform t in startingPoint.transform)
        {
            Patron p = t.GetComponent<Patron>();
            if (p.excitementLevel > highestlevel)
                highestlevel = p.excitementLevel;
        }

        if (level < highestlevel) return;

        level = Mathf.Clamp01((float)level);

        foreach (Transform t in startingPoint.transform)
        {
            if (Random.value > percentage)
            {
                Patron p = t.GetComponent<Patron>();
                p.SetExcitementLevel(Random.Range(level - 0.1f, level + 0.1f), playerIndex);
            }
        }
    }

    [Button]
    public void CreatePatrons()
    {
        DestroyAllPatrons();
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (Random.value < chanceToSpawn)
                {
                    GameObject patron = Instantiate(patronPrefab, startingPoint);
                    patron.transform.localPosition = new Vector3(j * xDist, i * yDist, i * zDist);
                }
            }
        }
    }

    [Button]
    public void DestroyAllPatrons()
    {
        for (int i = startingPoint.childCount - 1; i >= 0; i--)
        {

            bool editor = false;
#if UNITY_EDITOR

            if (!EditorApplication.isPlaying)
            {
                editor = true;
                DestroyImmediate(startingPoint.GetChild(i).gameObject);
            }
#endif
            if (!editor)
            {
                Destroy(startingPoint.GetChild(i).gameObject);
            }
        }

    }
}
