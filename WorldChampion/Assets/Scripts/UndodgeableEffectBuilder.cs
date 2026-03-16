using UnityEngine;

public class UndodgeableEffectBuilder : MonoBehaviour
{
    public SkinnedMeshRenderer skinnedMesh;
    public Material echoMat;
    public float echoDelay;
    public float fadeTime;

    public bool effectActive;

    public ActionTimer timer;

    public Color effectColor;
    public float startingOpacity;

    int numClones = 0;

    MaterialPropertyBlock mpb;

    bool inverted = false;

    private void Start()
    {
        mpb = new MaterialPropertyBlock();
        if (effectActive)
        {
            ActivateEffect();
        }

        inverted = transform.root.gameObject.GetComponent<ChampionBase>().IsInverted;
    }

    public void ActivateEffect()
    {
        effectActive = true;
        SpawnClone();
    }

    public void ActivateEffect(int timeinMs)
    {
        ActivateEffect();
        timer.RunParallelTimer(timeinMs, () =>
        {
            Deactivate();
        });
    }

    private void Update()
    {
        inverted = transform.root.gameObject.GetComponent<ChampionBase>().IsInverted;
    }

    public void Deactivate()
    {
        effectActive = false;
        timer.Cancel();
    }

    public void SpawnClone()
    {
        Mesh m = new Mesh();
        skinnedMesh.BakeMesh(m);
        numClones++;

        GameObject go = new GameObject("champClone (" + numClones + ")", new System.Type[] { typeof(MeshFilter), typeof(MeshRenderer) });

        Transform parent;
        GameObject holder = GameObject.FindWithTag("CloneEffectHolder");

        parent = holder != null ? holder.transform : transform;

        go.transform.SetParent(parent);
        go.transform.position = transform.position;
        go.transform.eulerAngles = new Vector3(0, inverted ? 90 : -90, 180);

        go.GetComponent<MeshFilter>().mesh = m;
        go.GetComponent<MeshRenderer>().material = echoMat;

        mpb.SetColor("_BaseColor", new Color(effectColor.r, effectColor.g, effectColor.b, startingOpacity));
        go.GetComponent<MeshRenderer>().SetPropertyBlock(mpb);

        LeanTween.value(startingOpacity, 0f, fadeTime).setOnUpdate((float x) =>
        {
            mpb.SetColor("_BaseColor", new Color(effectColor.r, effectColor.g, effectColor.b, x));
            go.GetComponent<MeshRenderer>().SetPropertyBlock(mpb);
        }).setOnComplete(() =>
        {
            Destroy(go);
        });

        timer.RunTimer(Mathf.RoundToInt(echoDelay * 1000), () =>
        {
            if (effectActive)
            {
                SpawnClone();
            }
        });
    }
}
