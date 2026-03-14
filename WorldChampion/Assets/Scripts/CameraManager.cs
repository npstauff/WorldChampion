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

    public void ToggleDeathCam(bool toggle)
    {
        mainCamera.gameObject.SetActive(!toggle);
        deathCamera.gameObject.SetActive(toggle);
    }
}
