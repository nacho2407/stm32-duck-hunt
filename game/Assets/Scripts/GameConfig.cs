using UnityEngine;

public class GameConfig: MonoBehaviour
{
    public static GameConfig Instance { get; private set; }

    public string port = "COMX";
    public int baudRate = 115200;
    public int threshold = -20; // 기본값, 설정 화면에서 변경 가능
                                // default value, adjustable on the settings screen

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
