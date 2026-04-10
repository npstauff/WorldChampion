
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager I { get; private set; }

    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(I);
        }
        I = this;
    }

    public Camera mainCamera;
    public Camera deathCamera;

    public Camera[] camerasToEncapsulate;
    public float minDistance;
    public float yOffset;
    public float padding = 1f;
    public float lerpSpeed = 0.5f;

    List<ChampionBase> targets = new List<ChampionBase>();

    public void ToggleDeathCam(bool toggle)
    {
        mainCamera.gameObject.SetActive(!toggle);
        deathCamera.gameObject.SetActive(toggle);
    }

    public void SetTargets()
    {
        targets = FindObjectsByType<ChampionBase>(FindObjectsSortMode.None).ToList();
    }

    public void SetTargets(params ChampionBase[] inc)
    {
        this.targets = inc.ToList();
    }

    private void Update()
    {
        if (targets.Count == 0)
        {
            targets = FindObjectsByType<ChampionBase>(FindObjectsSortMode.None).ToList();
        }
        if (targets.Count == 0) return;

        Bounds b = new Bounds(targets[0].center.transform.position, Vector3.zero);
        foreach (ChampionBase c in targets)
        {
            b.Encapsulate(c.center.transform.position);
        }

        foreach (Camera cam in camerasToEncapsulate)
        {
            float fov = cam.fieldOfView * Mathf.Deg2Rad;

            float aspect = cam.aspect;

            // get vertical and horizontal extents
            float height = b.extents.y;
            float width = b.extents.x;

            // distance needed to fit height
            float distanceY = height / Mathf.Tan(fov / 2f);

            // distance needed to fit width (account for aspect ratio)
            float distanceX = width / (Mathf.Tan(fov / 2f) * aspect);

            // pick the larger (so everything fits)
            float distance = Mathf.Max(distanceX, distanceY);

            // clamp minimum
            distance = Mathf.Max(distance, minDistance);

            distance *= distance == minDistance ? 1 : padding;

            Vector3 vec = b.center - cam.transform.forward * distance;
            vec.y += yOffset;

            cam.transform.position = Vector3.Lerp(cam.transform.position, vec, lerpSpeed * Time.deltaTime);
        }
    }
}
