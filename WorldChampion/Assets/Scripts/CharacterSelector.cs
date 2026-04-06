using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class CharacterSelector : MonoBehaviour
{
    public bool isReady;
    public PlayerInput input
    {
        get
        {
            return GetComponent<PlayerInput>();
        }
    }

    public MultiplayerEventSystem eventSystem
    {
        get
        {
            return GetComponent<MultiplayerEventSystem>();
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
