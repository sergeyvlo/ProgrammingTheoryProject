using UnityEngine;

// INHERITANCE
public class MenuMainManager : MonoBehaviour
{
    // ENCAPSULATION
    public static MenuMainManager Instance { get; private set; }

    public string PlayerName;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
