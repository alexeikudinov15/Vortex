using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameObject activePlayer;
    public GameObject activeCamera;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (activeCamera == null)
            activeCamera = FindAnyObjectByType<Camera>().gameObject;
    }
}
