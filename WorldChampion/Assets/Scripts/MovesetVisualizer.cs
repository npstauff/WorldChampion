using UnityEngine;

public class MovesetVisualizer : MonoBehaviour
{
    public Moveset moveset;
    public GameObject layer, node;
    public Transform parent;

    public void Visualize()
    {
        GameObject currentLayer = Instantiate(layer, parent);

        foreach (MoveData move in moveset.openers)
        {

        }
    }


}
