using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager _instance;

    void Awake()
    {
        if (_instance != null) { Destroy(gameObject); return; }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
